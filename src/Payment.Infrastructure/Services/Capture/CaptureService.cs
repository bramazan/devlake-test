using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Payment.Application.Interfaces;
using Payment.Contract.Common;
using Payment.Domain.Entities;
using Payment.Domain.Enums;
using Payment.Domain.Interfaces;
using Payment.Domain.Models;
using ContractV1 = Payment.Contract.V1.Payments;
using DomainModel = Payment.Domain.Models;

namespace Payment.Infrastructure.Services.Capture;

public class CaptureService : global::Payment.Application.Interfaces.ICaptureService
{
    private readonly IRepository<Transaction> _transactionRepository;
    private readonly IRepository<ConnectorConfiguration> _connectorConfigRepository;
    private readonly IConnectorRouter _connectorRouter;
    private readonly IAppDbContext _dbContext;
    private readonly ILogger<CaptureService> _logger;

    public CaptureService(
        IRepository<Transaction> transactionRepository,
        IRepository<ConnectorConfiguration> connectorConfigRepository,
        IConnectorRouter connectorRouter,
        IAppDbContext dbContext,
        ILogger<CaptureService> logger)
    {
        _transactionRepository = transactionRepository;
        _connectorConfigRepository = connectorConfigRepository;
        _connectorRouter = connectorRouter;
        _dbContext = dbContext;
        _logger = logger;
    }

    public async Task<Result<ContractV1.CaptureTransactionResponse>> CaptureTransactionAsync(
        Guid transactionId,
        decimal? amount,
        string? currency,
        string? reason,
        CancellationToken ct = default)
    {
        try
        {
            _logger.LogInformation(
                "Capture operation initiated: TransactionId={TransactionId}, Amount={Amount}, Currency={Currency}, Reason={Reason}",
                transactionId,
                amount,
                currency,
                reason);

            // 1. Load Transaction
            var transaction = await _transactionRepository.GetByIdAsync(transactionId, ct);
            if (transaction == null)
            {
                _logger.LogWarning("Capture failed: Transaction not found. TransactionId={TransactionId}", transactionId);
                return Result<ContractV1.CaptureTransactionResponse>.Failure(
                    ErrorCodes.TransactionNotFound,
                    "Transaction not found",
                    ErrorCategories.NotFound);
            }

            // 2. Determine capture amount and currency (null amount = full capture)
            var captureAmount = amount ?? (transaction.Amount - transaction.TotalCapturedAmount);
            var captureCurrency = currency ?? transaction.Currency;

            // 3. Domain Validation
            Payment.Domain.Entities.Capture capture;
            try
            {
                capture = transaction.AddCapture(captureAmount, captureCurrency, reason);
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogWarning(
                    "Capture validation failed: TransactionId={TransactionId}, Status={Status}, Error={Error}",
                    transactionId,
                    transaction.Status,
                    ex.Message);

                return Result<ContractV1.CaptureTransactionResponse>.Failure(
                    ErrorCodes.InvalidStatus,
                    ex.Message,
                    ErrorCategories.Validation);
            }

            // 4. Get Connector Configuration
            var connectorConfig = await _connectorConfigRepository.GetByIdAsync(transaction.ConnectorConfigId, ct);
            if (connectorConfig == null)
            {
                return Result<ContractV1.CaptureTransactionResponse>.Failure(
                    ErrorCodes.ConfigurationError,
                    "Connector configuration not found",
                    ErrorCategories.SystemError);
            }


            // 5. Get Pre-Auth Connector
            IPreAuthConnector preAuthConnector;
            try
            {
                preAuthConnector = _connectorRouter.GetPreAuthConnector(connectorConfig);
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogWarning(
                    "Capture connector not available: TransactionId={TransactionId}, Connector={Connector}, Error={Error}",
                    transactionId,
                    connectorConfig.Connector?.Type,
                    ex.Message);

                return Result<ContractV1.CaptureTransactionResponse>.Failure(
                    ErrorCodes.SystemError,
                    $"Capture operation not supported for connector {connectorConfig.Connector?.Type}",
                    ErrorCategories.ConnectorError);
            }

            // 6. Prepare Router Data for Capture
            var captureRequest = new DomainModel.CaptureRequest
            {
                ProviderTransactionId = transaction.Details?.ProviderTransactionId ?? transaction.BasketId ?? transaction.Id.ToString(),
                Amount = captureAmount,
                Currency = captureCurrency,
                Reason = reason
            };

            var routerData = PaymentRouterData<DomainModel.CaptureRequest, DomainModel.CaptureResponse>.Create(
                flowId: Guid.NewGuid().ToString(),
                merchantId: transaction.MerchantId.ToString(),
                config: connectorConfig,
                request: captureRequest,
                authType: new ConnectorAuthType.NoAuth()
            );

            // 7. Call Bank API for Capture
            _logger.LogInformation(
                "Calling capture connector: TransactionId={TransactionId}, Amount={Amount}, Connector={Connector}",
                transactionId,
                captureAmount,
                connectorConfig.Connector?.Type);

            var captureResult = await preAuthConnector.ProcessCaptureAsync(routerData, ct);

            // 8. Update Transaction based on Bank Response
            if (captureResult.Response == null || !captureResult.Response.Success)
            {
                var errorCode = captureResult.Response?.Error?.Code ?? "CAPTURE_FAILED";
                var errorMessage = captureResult.Response?.Error?.Message ?? "Bank capture operation failed";

                // Mark capture as failed
                transaction.MarkCaptureFailed(capture.Id, errorCode, errorMessage);

                _transactionRepository.Update(transaction);
                await _dbContext.SaveChangesAsync(ct);

                _logger.LogError(
                    "Bank capture failed: TransactionId={TransactionId}, BankError={Error}",
                    transactionId,
                    errorMessage);

                return Result<ContractV1.CaptureTransactionResponse>.Failure(
                    errorCode,
                    $"Capture operation failed: {errorMessage}",
                    ErrorCategories.ConnectorError);
            }

            // 9. Mark capture as completed
            transaction.MarkCaptureCompleted(
                capture.Id, 
                captureAmount, 
                captureResult.Response.ConnectorCaptureId ?? "UNKNOWN");

            _transactionRepository.Update(transaction);
            await _dbContext.SaveChangesAsync(ct);

            _logger.LogInformation(
                "Capture completed successfully: TransactionId={TransactionId}, CaptureId={CaptureId}, Amount={Amount}, Status={Status}",
                transactionId,
                capture.Id,
                captureAmount,
                transaction.Status);

            // 10. Build Response
            return Result<ContractV1.CaptureTransactionResponse>.Success(
                new ContractV1.CaptureTransactionResponse
                {
                    CaptureId = capture.Id.ToString(),
                    TransactionId = transactionId.ToString(),
                    Amount = new Domain.ValueObjects.Money(captureAmount, captureCurrency),
                    Status = transaction.Status.ToString().ToUpperInvariant(),
                    TotalCaptured = transaction.TotalCapturedAmount,
                    RemainingAmount = transaction.Amount - transaction.TotalCapturedAmount,
                    CapturedAt = capture.CompletedAt,
                    Message = transaction.Status == TransactionStatus.Completed
                        ? "Full capture completed successfully"
                        : "Partial capture completed successfully"
                });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex,
                "Unexpected error during capture operation: TransactionId={TransactionId}",
                transactionId);

            return Result<ContractV1.CaptureTransactionResponse>.Failure(
                ErrorCodes.SystemError,
                "An unexpected error occurred during capture operation",
                ErrorCategories.SystemError);
        }
    }
}

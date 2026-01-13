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

namespace Payment.Infrastructure.Services.Cancellation;

public class VoidService : global::Payment.Application.Interfaces.IVoidService
{
    private readonly IRepository<Transaction> _transactionRepository;
    private readonly IRepository<ConnectorConfiguration> _connectorConfigRepository;
    private readonly IConnectorRouter _connectorRouter;
    private readonly IAppDbContext _dbContext;
    private readonly ILogger<VoidService> _logger;

    public VoidService(
        IRepository<Transaction> transactionRepository,
        IRepository<ConnectorConfiguration> connectorConfigRepository,
        IConnectorRouter connectorRouter,
        IAppDbContext dbContext,
        ILogger<VoidService> logger)
    {
        _transactionRepository = transactionRepository;
        _connectorConfigRepository = connectorConfigRepository;
        _connectorRouter = connectorRouter;
        _dbContext = dbContext;
        _logger = logger;
    }

    public async Task<Result<ContractV1.VoidTransactionResponse>> VoidTransactionAsync(
        Guid transactionId,
        string? reason,
        CancellationToken ct = default)
    {
        try
        {
            _logger.LogInformation(
                "Void operation initiated: TransactionId={TransactionId}, Reason={Reason}",
                transactionId,
                reason);

            // 1. Load Transaction
            var transaction = await _transactionRepository.GetByIdAsync(transactionId, ct);
            if (transaction == null)
            {
                _logger.LogWarning("Void failed: Transaction not found. TransactionId={TransactionId}", transactionId);
                return Result<ContractV1.VoidTransactionResponse>.Failure(
                    ErrorCodes.TransactionNotFound,
                    "Transaction not found",
                    ErrorCategories.NotFound);
            }

            // 2. Domain Validation
            try
            {
                transaction.MarkAsCanceled(reason);
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogWarning(
                    "Void validation failed: TransactionId={TransactionId}, Status={Status}, Error={Error}",
                    transactionId,
                    transaction.Status,
                    ex.Message);

                return Result<ContractV1.VoidTransactionResponse>.Failure(
                    ErrorCodes.InvalidStatus,
                    ex.Message,
                    ErrorCategories.Validation);
            }

            // 3. Get Connector Configuration
            var connectorConfig = await _connectorConfigRepository.GetByIdAsync(transaction.ConnectorConfigId, ct);
            if (connectorConfig == null)
            {
                return Result<ContractV1.VoidTransactionResponse>.Failure(
                    ErrorCodes.ConfigurationError,
                    "Connector configuration not found",
                    ErrorCategories.SystemError);
            }

            // 4. Get Connector
            var connector = _connectorRouter.GetConnector(connectorConfig);
            if (connector is not IVoidConnector voidConnector)
            {
                _logger.LogWarning(
                    "Void connector not available: TransactionId={TransactionId}, Connector={Connector}",
                    transactionId,
                    connectorConfig.Connector?.Type);

                return Result<ContractV1.VoidTransactionResponse>.Failure(
                    ErrorCodes.SystemError,
                    $"Void operation not supported for connector {connectorConfig.Connector?.Type}",
                    ErrorCategories.ConnectorError);
            }

            // 5. Prepare Router Data
            var voidRequest = new DomainModel.VoidRequest
            {
                TransactionId = transactionId.ToString()
            };

            var routerData = PaymentRouterData<DomainModel.VoidRequest, DomainModel.VoidResponse>.Create(
                flowId: Guid.NewGuid().ToString(),
                merchantId: transaction.MerchantId.ToString(),
                config: connectorConfig,
                request: voidRequest,
                authType: new ConnectorAuthType.NoAuth()
            );

            // 6. Call Bank API
            _logger.LogInformation(
                "Calling void connector: TransactionId={TransactionId}, Connector={Connector}",
                transactionId,
                connectorConfig.Connector?.Type);  
            var voidResult = await voidConnector.ProcessVoidAsync(routerData, ct);

            // 7. Update Transaction based on Bank Response
            if (voidResult.Response == null || !voidResult.Response.IsSuccess)
            {
                var errorMessage = voidResult.Response?.ErrorMessage ?? "Bank void operation failed";

                _logger.LogError(
                    "Bank void failed: TransactionId={TransactionId}, BankError={Error}",
                    transactionId,
                    errorMessage);

                return Result<ContractV1.VoidTransactionResponse>.Failure(
                    ErrorCodes.PaymentFailed,
                    $"Void operation failed: {errorMessage}",
                    ErrorCategories.ConnectorError);
            }

            // 8. Persist
            // No need to call Update() - entity is already tracked by EF Core
            await _dbContext.SaveChangesAsync(ct);

            _logger.LogInformation(
                "Void operation completed successfully: TransactionId={TransactionId}",
                transactionId);

            // 9. Return Response
            return Result<ContractV1.VoidTransactionResponse>.Success(new ContractV1.VoidTransactionResponse
            {
                TransactionId = transaction.Id.ToString(),
                Status = "VOIDED",
                VoidedAt = transaction.UpdatedAt,
                Message = "Transaction voided successfully"
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error voiding transaction {TransactionId}", transactionId);
            return Result<ContractV1.VoidTransactionResponse>.Failure(
                ErrorCodes.SystemError,
                ex.Message,
                ErrorCategories.SystemError);
        }
    }
}

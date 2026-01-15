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

namespace Payment.Infrastructure.Services.Refund;

public class RefundService : Payment.Application.Interfaces.IRefundService
{
    private readonly IRepository<Transaction> _transactionRepository;
    private readonly IRepository<ConnectorConfiguration> _connectorConfigRepository;
    private readonly IConnectorRouter _connectorRouter;
    private readonly IAppDbContext _dbContext;
    private readonly ILogger<RefundService> _logger;

    public RefundService(
        IRepository<Transaction> transactionRepository,
        IRepository<ConnectorConfiguration> connectorConfigRepository,
        IConnectorRouter connectorRouter,
        IAppDbContext dbContext,
        ILogger<RefundService> logger)
    {
        _transactionRepository = transactionRepository;
        _connectorConfigRepository = connectorConfigRepository;
        _connectorRouter = connectorRouter;
        _dbContext = dbContext;
        _logger = logger;
    }

    public async Task<Result<ContractV1.RefundTransactionResponse>> RefundTransactionAsync(
        Guid transactionId,
        decimal? amount,
        string? currency,
        string? reason,
        CancellationToken ct = default)
    {
        try
        {
            _logger.LogInformation(
                "Refund operation initiated: TransactionId={TransactionId}, Amount={Amount}, Currency={Currency}, Reason={Reason}",
                transactionId,
                amount,
                currency,
                reason);

            // 1. Load Transaction
            var transaction = await _transactionRepository.GetByIdAsync(transactionId, ct, t => t.Details);
            if (transaction == null)
            {
                _logger.LogWarning("Refund failed: Transaction not found. TransactionId={TransactionId}", transactionId);
                return Result<ContractV1.RefundTransactionResponse>.Failure(
                    ErrorCodes.TransactionNotFound,
                    "Transaction not found",
                    ErrorCategories.NotFound);
            }

            // 2. Determine refund amount
            var refundAmount = amount ?? transaction.Amount;
            var refundCurrency = currency ?? transaction.Currency;

            // 3. Validate refund amount
            if (refundAmount <= 0)
            {
                return Result<ContractV1.RefundTransactionResponse>.Failure(
                    ErrorCodes.ValidationError,
                    "Refund amount must be greater than zero",
                    ErrorCategories.Validation);
            }

            if (refundAmount > transaction.Amount)
            {
                return Result<ContractV1.RefundTransactionResponse>.Failure(
                    ErrorCodes.ValidationError,
                    $"Refund amount ({refundAmount}) cannot exceed original transaction amount ({transaction.Amount})",
                    ErrorCategories.Validation);
            }

            // 4. Validate transaction status
            if (transaction.Status != TransactionStatus.Completed)
            {
                _logger.LogWarning(
                    "Refund validation failed: TransactionId={TransactionId}, Status={Status}",
                    transactionId,
                    transaction.Status);

                return Result<ContractV1.RefundTransactionResponse>.Failure(
                    ErrorCodes.InvalidStatus,
                    $"Transaction cannot be refunded. Current status: {transaction.Status}",
                    ErrorCategories.Validation);
            }

            // 5. Get Connector Configuration
            var connectorConfig = await _connectorConfigRepository.GetByIdAsync(transaction.ConnectorConfigId, ct);
            if (connectorConfig == null)
            {
                return Result<ContractV1.RefundTransactionResponse>.Failure(
                    ErrorCodes.ConfigurationError,
                    "Connector configuration not found",
                    ErrorCategories.SystemError);
            }

            // 6. Get Connector and check refund capability
            var connector = _connectorRouter.GetConnector(connectorConfig);

            // Check if connector supports refund operations
            if (connector is not IRefundConnector refundConnector)
            {
                _logger.LogWarning(
                    "Refund not available: TransactionId={TransactionId}, Connector={Connector}",
                    transactionId,
                    connectorConfig.Connector?.Type);

                return Result<ContractV1.RefundTransactionResponse>.Failure(
                    ErrorCodes.SystemError,
                    $"Refund operation not supported for connector {connectorConfig.Connector?.Type}",
                    ErrorCategories.ConnectorError);
            }

            // 7. Prepare Router Data
            var refundRequest = new DomainModel.RefundRequest
            {
                TransactionId = transactionId.ToString(),
                Amount = refundAmount,
                Currency = refundCurrency,
                Reason = reason
            };

            var routerData = PaymentRouterData<DomainModel.RefundRequest, DomainModel.RefundResponse>.Create(
                flowId: Guid.NewGuid().ToString(),
                merchantId: transaction.MerchantId.ToString(),
                config: connectorConfig,
                request: refundRequest,
                authType: new ConnectorAuthType.NoAuth()
            );

            // 8. Call Bank API
            _logger.LogInformation(
                "Calling refund connector: TransactionId={TransactionId}, Amount={Amount}, Connector={Connector}",
                transactionId,
                refundAmount,
                connectorConfig.Connector?.Type);

            var refundResult = await refundConnector.ProcessRefundAsync(routerData, ct);

            // 9. Handle Bank Response
            if (refundResult.Response == null || !refundResult.Response.Success)
            {
                var errorMessage = refundResult.Response?.Error?.Message ?? "Bank refund operation failed";

                _logger.LogError(
                    "Bank refund failed: TransactionId={TransactionId}, BankError={Error}",
                    transactionId,
                    errorMessage);

                return Result<ContractV1.RefundTransactionResponse>.Failure(
                    ErrorCodes.PaymentFailed,
                    $"Refund operation failed: {errorMessage}",
                    ErrorCategories.ConnectorError);
            }

            // 10. Update Transaction Status
            var totalRefunded = (transaction.RefundedAmount ?? 0) + refundAmount;
            if (totalRefunded >= transaction.Amount)
            {
                transaction.MarkAsRefunded(reason);
            }
            else
            {
                transaction.MarkAsPartiallyRefunded(refundAmount, reason);
            }

            // 11. Persist
            await _dbContext.SaveChangesAsync(ct);

            _logger.LogInformation(
                "Refund operation completed successfully: TransactionId={TransactionId}, RefundedAmount={RefundedAmount}",
                transactionId,
                refundAmount);

            // 12. Return Response
            return Result<ContractV1.RefundTransactionResponse>.Success(new ContractV1.RefundTransactionResponse
            {
                TransactionId = transaction.Id.ToString(),
                RefundId = refundResult.Response.ConnectorRefundId,
                RefundedAmount = refundAmount,
                Status = totalRefunded >= transaction.Amount ? "REFUNDED" : "PARTIALLY_REFUNDED",
                RefundedAt = DateTime.UtcNow,
                Message = $"Refund of {refundAmount} {refundCurrency} completed successfully"
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error refunding transaction {TransactionId}", transactionId);
            return Result<ContractV1.RefundTransactionResponse>.Failure(
                ErrorCodes.SystemError,
                ex.Message,
                ErrorCategories.SystemError);
        }
    }
}

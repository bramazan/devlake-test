using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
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

public class RefundService : global::Payment.Application.Interfaces.IRefundService
{
    private readonly IRepository<Transaction> _transactionRepository;
    private readonly IRepository<ConnectorConfiguration> _connectorConfigRepository;
    private readonly IConnectorRouter _connectorRouter;
    private readonly IAppDbContext _dbContext;
    private readonly ISplitCalculator _splitCalculator;
    private readonly ILogger<RefundService> _logger;

    public RefundService(
        IRepository<Transaction> transactionRepository,
        IRepository<ConnectorConfiguration> connectorConfigRepository,
        IConnectorRouter connectorRouter,
        IAppDbContext dbContext,
        ISplitCalculator splitCalculator,
        ILogger<RefundService> logger)
    {
        _transactionRepository = transactionRepository;
        _connectorConfigRepository = connectorConfigRepository;
        _connectorRouter = connectorRouter;
        _dbContext = dbContext;
        _splitCalculator = splitCalculator;
        _logger = logger;
    }

    public async Task<Result<ContractV1.RefundTransactionResponse>> RefundTransactionAsync(
        Guid transactionId,
        decimal? amount,
        string? reason,
        CancellationToken ct = default)
    {
        try
        {
            _logger.LogInformation(
                "Refund operation initiated: TransactionId={TransactionId}, Amount={Amount}, Reason={Reason}",
                transactionId,
                amount,
                reason);

            // 1. Load Transaction
            var transaction = await _transactionRepository.GetByIdAsync(transactionId, ct);
            if (transaction == null)
            {
                _logger.LogWarning("Refund failed: Transaction not found. TransactionId={TransactionId}", transactionId);
                return Result<ContractV1.RefundTransactionResponse>.Failure(
                    ErrorCodes.TransactionNotFound,
                    "Transaction not found",
                    ErrorCategories.NotFound);
            }

            // 2. Determine refund amount (null = full refund)
            var refundAmount = amount ?? transaction.Amount;
            
            // 3. Domain Validation
            Payment.Domain.Entities.Refund refund;
            try
            {
                refund = transaction.AddRefund(refundAmount, transaction.Currency, reason);
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogWarning(
                    "Refund validation failed: TransactionId={TransactionId}, Status={Status}, Error={Error}",
                    transactionId,
                    transaction.Status,
                    ex.Message);

                return Result<ContractV1.RefundTransactionResponse>.Failure(
                    ErrorCodes.InvalidStatus,
                    ex.Message,
                    ErrorCategories.Validation);
            }

            // 4. Get Connector Configuration
            var connectorConfig = await _connectorConfigRepository.GetByIdAsync(transaction.ConnectorConfigId, ct);
            if (connectorConfig == null)
            {
                return Result<ContractV1.RefundTransactionResponse>.Failure(
                    ErrorCodes.ConfigurationError,
                    "Connector configuration not found",
                    ErrorCategories.SystemError);
            }

            // 5. Get Refund Connector
            var refundConnector = _connectorRouter.GetRefundConnector(connectorConfig);
            if (refundConnector == null)
            {
                _logger.LogWarning(
                    "Refund connector not available: TransactionId={TransactionId}, Connector={Connector}",
                    transactionId,
                    connectorConfig.Connector?.Type);

                return Result<ContractV1.RefundTransactionResponse>.Failure(
                    ErrorCodes.SystemError,
                    $"Refund operation not supported for connector {connectorConfig.Connector?.Type}",
                    ErrorCategories.ConnectorError);
            }

            // 6. Prepare Router Data
            var refundRequest = new DomainModel.RefundRequest
            {
                TransactionId = transactionId.ToString(),
                Amount = refundAmount,
                Currency = transaction.Currency,
                Reason = reason
            };

            var routerData = PaymentRouterData<DomainModel.RefundRequest, DomainModel.RefundResponse>.Create(
                flowId: Guid.NewGuid().ToString(),
                merchantId: transaction.MerchantId.ToString(),
                config: connectorConfig,
                request: refundRequest,
                authType: new ConnectorAuthType.NoAuth()
            );

            // 7. Call Bank API
            _logger.LogInformation(
                "Calling refund connector: TransactionId={TransactionId}, Amount={Amount}, Connector={Connector}",
                transactionId,
                refundAmount,
                connectorConfig.Connector?.Type);

            var refundResult = await refundConnector.ProcessRefundAsync(routerData, ct);

            // 8. Update Transaction based on Bank Response
            if (refundResult.Response == null || !refundResult.Response.Success)
            {
                var errorCode = refundResult.Response?.Error?.Code ?? "REFUND_FAILED";
                var errorMessage = refundResult.Response?.Error?.Message ?? "Bank refund operation failed";

                // Mark refund as failed
                transaction.MarkRefundFailed(refund.Id, errorCode, errorMessage);

                _transactionRepository.Update(transaction);
                await _dbContext.SaveChangesAsync(ct);

                _logger.LogError(
                    "Bank refund failed: TransactionId={TransactionId}, BankError={Error}",
                    transactionId,
                    errorMessage);

                return Result<ContractV1.RefundTransactionResponse>.Failure(
                    errorCode,
                    $"Refund operation failed: {errorMessage}",
                    ErrorCategories.ConnectorError);
            }

            // 9. Mark refund as completed
            transaction.MarkRefundCompleted(refund.Id, refundAmount, refundResult.Response.ConnectorRefundId);

            // Calculate and Save Refund Split
            try
            {
                var originalSplit = _dbContext.TransactionSplits
                    .FirstOrDefault(s => s.TransactionId == transactionId);

                if (originalSplit != null)
                {
                    var originalResult = new SplitResult(originalSplit.PlatformAmount, originalSplit.SubMerchantAmount, originalSplit.RemainingAmount);
                    var refundSplit = _splitCalculator.CalculateRefund(refundAmount, transaction.Amount, originalResult);

                    var refundSplitEntity = new TransactionSplit(
                        transaction.Id,
                        -refundSplit.PlatformAmount,
                        -refundSplit.SubMerchantAmount,
                        -refundSplit.RemainingAmount
                    );
                    
                    await _dbContext.TransactionSplits.AddAsync(refundSplitEntity, ct);
                     _logger.LogInformation("Refund split calculated for Transaction {TransactionId}: Platform={Platform}, Sub={Sub}, Rem={Rem}", 
                        transaction.Id, -refundSplit.PlatformAmount, -refundSplit.SubMerchantAmount, -refundSplit.RemainingAmount);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error calculating refund split for Transaction {TransactionId}", transaction.Id);
            }

            _transactionRepository.Update(transaction);
            await _dbContext.SaveChangesAsync(ct);

            _logger.LogInformation(
                "Refund operation completed successfully: TransactionId={TransactionId}, RefundId={RefundId}, Status={Status}",
                transactionId,
                refund.Id,
                transaction.Status);

            // 10. Build Response
            var isFullRefund = transaction.TotalRefundedAmount >= transaction.Amount;

            return Result<ContractV1.RefundTransactionResponse>.Success(new ContractV1.RefundTransactionResponse
            {
                RefundId = refund.Id.ToString(),
                TransactionId = transactionId.ToString(),
                Amount = new Domain.ValueObjects.Money(refundAmount, transaction.Currency),
                Status = transaction.Status.ToString().ToUpperInvariant(),
                TotalRefunded = transaction.TotalRefundedAmount,
                RemainingAmount = transaction.Amount - transaction.TotalRefundedAmount,
                RefundedAt = refund.UpdatedAt,
                Message = transaction.Status == TransactionStatus.Refunded
                    ? "Full refund completed successfully"
                    : "Partial refund completed successfully"
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex,
                "Unexpected error during refund operation: TransactionId={TransactionId}",
                transactionId);

            return Result<ContractV1.RefundTransactionResponse>.Failure(
                ErrorCodes.SystemError,
                "An unexpected error occurred during refund operation",
                ErrorCategories.SystemError);
        }
    }
}

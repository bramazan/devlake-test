using Payment.Domain.Common;
using Payment.Domain.Entities;
using Payment.Domain.Interfaces;
using Payment.Application.Interfaces;
using Microsoft.Extensions.Logging;

namespace Payment.Infrastructure.Services.Ledger;

public class LedgerService : ILedgerService
{
    private readonly ILedgerClient _ledgerClient;
    private readonly IRepository<Transaction> _transactionRepository;
    private readonly IAppDbContext _dbContext;
    private readonly ILogger<LedgerService> _logger;

    public LedgerService(
        ILedgerClient ledgerClient,
        IRepository<Transaction> transactionRepository,
        IAppDbContext dbContext,
        ILogger<LedgerService> logger)
    {
        _ledgerClient = ledgerClient;
        _transactionRepository = transactionRepository;
        _dbContext = dbContext;
        _logger = logger;
    }

    public async Task<Result<string>> RecordPaymentAsync(Guid transactionId, decimal amount, string currency)
    {
        var transaction = await _transactionRepository.GetByIdAsync(transactionId);
        if (transaction == null)
        {
            return Result<string>.Failure("NOT_FOUND", "Transaction not found");
        }

        var amountInCents = (long)(amount * 100); // Formance uses integers (cents)
        
        var ledgerRequest = new
        {
            postings = new[]
            {
                new
                {
                    source = "assets:receivable:user",
                    destination = $"liabilities:merchant:{transaction.MerchantId}:pending",
                    amount = amountInCents,
                    asset = currency
                }
            },
            metadata = new
            {
                transaction_id = transactionId.ToString(),
                type = "PAYMENT",
                order_id = transaction.OrderId
            }
        };

        var result = await _ledgerClient.CreateTransactionAsync("odeal", ledgerRequest);
        
        if (result.IsSuccess)
        {
            transaction.SetLedgerTransactionId(result.Data!);
            _transactionRepository.Update(transaction);
            await _dbContext.SaveChangesAsync();
            _logger.LogInformation("Ledger transaction recorded for payment {TransactionId}: {LedgerTxId}", transactionId, result.Data);
        }
        else
        {
            _logger.LogError("Failed to record ledger transaction for payment {TransactionId}: {Error}", transactionId, result.ErrorMessage);
        }

        return result;
    }

    public async Task<Result<string>> RecordRefundAsync(Guid transactionId, Guid refundId, decimal amount, string currency)
    {
        var transaction = await _transactionRepository.GetByIdAsync(transactionId);
        if (transaction == null)
        {
            return Result<string>.Failure("NOT_FOUND", "Transaction not found");
        }

        var amountInCents = (long)(amount * 100);
        
        var ledgerRequest = new
        {
            postings = new[]
            {
                new
                {
                    source = $"liabilities:merchant:{transaction.MerchantId}:pending",
                    destination = "assets:receivable:user", // Simplified reversal
                    amount = amountInCents,
                    asset = currency
                }
            },
            metadata = new
            {
                transaction_id = transactionId.ToString(),
                refund_id = refundId.ToString(),
                type = "REFUND"
            }
        };

        var result = await _ledgerClient.CreateTransactionAsync("odeal", ledgerRequest);
        
        if (result.IsSuccess)
        {
            _logger.LogInformation("Ledger transaction recorded for refund {RefundId}: {LedgerTxId}", refundId, result.Data);
        }

        return result;
    }
}

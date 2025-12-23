using System.Diagnostics;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Payment.Domain.Common;
using Payment.Domain.Entities;
using Payment.Domain.Enums;
using Payment.Domain.Interfaces;
using Payment.Domain.Models;

namespace Payment.Infrastructure.Services.Reconciliation;

/// <summary>
/// Service for reconciling payment transactions with Formance ledger entries.
/// </summary>
public class ReconciliationService : IReconciliationService
{
    private readonly ILedgerClient _ledgerClient;
    private readonly IRepository<Transaction> _transactionRepository;
    private readonly ReconciliationOptions _options;
    private readonly ILogger<ReconciliationService> _logger;

    public ReconciliationService(
        ILedgerClient ledgerClient,
        IRepository<Transaction> transactionRepository,
        IOptions<ReconciliationOptions> options,
        ILogger<ReconciliationService> logger)
    {
        _ledgerClient = ledgerClient;
        _transactionRepository = transactionRepository;
        _options = options.Value;
        _logger = logger;
    }

    public async Task<Result<ReconciliationReport>> RunReconciliationAsync(
        DateOnly startDate,
        DateOnly endDate,
        Guid? merchantId = null,
        CancellationToken cancellationToken = default)
    {
        // LedgerTransactionId removed from Transaction entity per DBML alignment
        // Reconciliation service needs redesign to use a separate correlation table
        _logger.LogWarning(
            "Reconciliation service is temporarily disabled. LedgerTransactionId removed from Transaction entity.");
        
        return await Task.FromResult(Result<ReconciliationReport>.Failure(
            "NOT_SUPPORTED", 
            "Reconciliation service is temporarily disabled pending redesign"));
    }

    private async Task<List<Transaction>> GetDatabaseTransactionsAsync(
        DateOnly startDate,
        DateOnly endDate,
        Guid? merchantId,
        CancellationToken cancellationToken)
    {
        var startDateTime = startDate.ToDateTime(TimeOnly.MinValue);
        var endDateTime = endDate.ToDateTime(TimeOnly.MaxValue);

        var allTransactions = await _transactionRepository.GetAllAsync(cancellationToken);
        
        return allTransactions
            .Where(t => t.CreatedAt >= startDateTime && t.CreatedAt <= endDateTime)
            .Where(t => t.Status == TransactionStatus.Completed || t.Status == TransactionStatus.Refunded)
            .Where(t => merchantId == null || t.MerchantId == merchantId)
            .ToList();
    }
}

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
        var stopwatch = Stopwatch.StartNew();
        var report = new ReconciliationReport
        {
            StartDate = startDate,
            EndDate = endDate
        };

        _logger.LogInformation(
            "Starting reconciliation for date range {StartDate} to {EndDate}, MerchantId: {MerchantId}",
            startDate, endDate, merchantId?.ToString() ?? "ALL");

        try
        {
            // Step 1: Get transactions from database
            var dbTransactions = await GetDatabaseTransactionsAsync(startDate, endDate, merchantId, cancellationToken);
            report.TotalDbTransactions = dbTransactions.Count;
            
            _logger.LogInformation("Found {Count} transactions in database", dbTransactions.Count);

            // Step 2: Get transactions from Formance Ledger
            var ledgerResult = await _ledgerClient.GetTransactionsAsync(
                _options.LedgerName,
                startDate,
                endDate,
                _options.BatchSize);

            if (!ledgerResult.IsSuccess)
            {
                _logger.LogError("Failed to fetch ledger transactions: {Error}", ledgerResult.ErrorMessage);
                return Result<ReconciliationReport>.Failure("LEDGER_ERROR", ledgerResult.ErrorMessage ?? "Failed to fetch ledger");
            }

            var ledgerTransactions = ledgerResult.Data!;
            report.TotalLedgerTransactions = ledgerTransactions.Count;
            
            _logger.LogInformation("Found {Count} transactions in ledger", ledgerTransactions.Count);

            // Step 3: Build lookup dictionaries
            var dbByLedgerId = dbTransactions
                .Where(t => !string.IsNullOrEmpty(t.LedgerTransactionId))
                .ToDictionary(t => t.LedgerTransactionId!, t => t);

            var ledgerById = ledgerTransactions
                .ToDictionary(l => l.TxId, l => l);

            // Step 4: Match and compare
            var matchedLedgerIds = new HashSet<string>();

            foreach (var dbTx in dbTransactions)
            {
                if (string.IsNullOrEmpty(dbTx.LedgerTransactionId))
                {
                    // Transaction not yet synced to ledger
                    report.PendingSyncCount++;
                    report.Discrepancies.Add(new ReconciliationDiscrepancy(
                        TransactionId: dbTx.Id,
                        LedgerTransactionId: null,
                        Status: ReconciliationStatus.PENDING_SYNC,
                        DbAmount: dbTx.Amount,
                        LedgerAmount: null,
                        Difference: null,
                        Notes: "Transaction has no LedgerTransactionId"));
                    continue;
                }

                if (ledgerById.TryGetValue(dbTx.LedgerTransactionId, out var ledgerTx))
                {
                    matchedLedgerIds.Add(dbTx.LedgerTransactionId);
                    
                    // Compare amounts
                    var dbAmountCents = (long)(dbTx.Amount * 100);
                    var ledgerAmountCents = ledgerTx.AmountInCents;

                    if (dbAmountCents == ledgerAmountCents)
                    {
                        report.MatchedCount++;
                    }
                    else
                    {
                        report.MismatchCount++;
                        report.Discrepancies.Add(new ReconciliationDiscrepancy(
                            TransactionId: dbTx.Id,
                            LedgerTransactionId: dbTx.LedgerTransactionId,
                            Status: ReconciliationStatus.AMOUNT_MISMATCH,
                            DbAmount: dbTx.Amount,
                            LedgerAmount: ledgerTx.Amount,
                            Difference: dbTx.Amount - ledgerTx.Amount,
                            Notes: "Amount mismatch between database and ledger"));
                    }
                }
                else
                {
                    // In DB but not in Ledger
                    report.OrphanDbCount++;
                    report.Discrepancies.Add(new ReconciliationDiscrepancy(
                        TransactionId: dbTx.Id,
                        LedgerTransactionId: dbTx.LedgerTransactionId,
                        Status: ReconciliationStatus.ORPHAN_DB,
                        DbAmount: dbTx.Amount,
                        LedgerAmount: null,
                        Difference: null,
                        Notes: "Transaction exists in database but not found in ledger"));
                }
            }

            // Step 5: Find orphan ledger entries
            foreach (var ledgerTx in ledgerTransactions)
            {
                if (!matchedLedgerIds.Contains(ledgerTx.TxId))
                {
                    report.OrphanLedgerCount++;
                    report.Discrepancies.Add(new ReconciliationDiscrepancy(
                        TransactionId: ledgerTx.GetPaymentTransactionId(),
                        LedgerTransactionId: ledgerTx.TxId,
                        Status: ReconciliationStatus.ORPHAN_LEDGER,
                        DbAmount: null,
                        LedgerAmount: ledgerTx.Amount,
                        Difference: null,
                        Notes: "Entry exists in ledger but not matched in database"));
                }
            }

            stopwatch.Stop();
            report.Duration = stopwatch.Elapsed;

            _logger.LogInformation(
                "Reconciliation completed in {Duration}. Matched: {Matched}, Mismatches: {Mismatch}, OrphanDB: {OrphanDB}, OrphanLedger: {OrphanLedger}, PendingSync: {PendingSync}",
                report.Duration,
                report.MatchedCount,
                report.MismatchCount,
                report.OrphanDbCount,
                report.OrphanLedgerCount,
                report.PendingSyncCount);

            return Result<ReconciliationReport>.Success(report);
        }
        catch (Exception ex)
        {
            stopwatch.Stop();
            _logger.LogError(ex, "Reconciliation failed after {Duration}", stopwatch.Elapsed);
            return Result<ReconciliationReport>.Failure("SYSTEM_ERROR", $"Reconciliation failed: {ex.Message}");
        }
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
            .Where(t => t.Status == TransactionStatus.Completed || t.Status == TransactionStatus.Refunded || t.Status == TransactionStatus.PartiallyRefunded)
            .Where(t => merchantId == null || t.MerchantId == merchantId)
            .ToList();
    }
}

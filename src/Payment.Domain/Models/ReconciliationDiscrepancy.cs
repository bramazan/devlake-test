namespace Payment.Domain.Models;

/// <summary>
/// Represents a discrepancy found during reconciliation.
/// </summary>
public record ReconciliationDiscrepancy(
    Guid? TransactionId,
    string? LedgerTransactionId,
    Enums.ReconciliationStatus Status,
    decimal? DbAmount,
    decimal? LedgerAmount,
    decimal? Difference,
    string? Notes);

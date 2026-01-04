using Payment.Domain.Common;
using Payment.Domain.Models;

namespace Payment.Domain.Interfaces;

/// <summary>
/// Service for handling transaction refund operations.
/// </summary>
public interface IRefundService
{
    /// <summary>
    /// Refunds a previously captured transaction (full or partial).
    /// </summary>
    Task<Result<RefundTransactionResponse>> RefundAsync(
        RefundTransactionRequest request, 
        CancellationToken ct = default);
}

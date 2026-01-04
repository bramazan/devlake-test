using Payment.Domain.Common;
using Payment.Domain.Models;

namespace Payment.Domain.Interfaces;

/// <summary>
/// Service for handling transaction void operations.
/// </summary>
public interface IVoidService
{
    /// <summary>
    /// Voids (cancels) a previously authorized or captured transaction.
    /// </summary>
    Task<Result<VoidTransactionResponse>> VoidAsync(
        VoidTransactionRequest request, 
        CancellationToken ct = default);
}

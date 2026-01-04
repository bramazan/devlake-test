using Payment.Domain.Common;
using Payment.Domain.Models;

namespace Payment.Domain.Interfaces;

/// <summary>
/// Service for handling pre-authorization capture operations.
/// </summary>
public interface ICaptureService
{
    /// <summary>
    /// Captures a previously authorized (pre-auth) transaction.
    /// </summary>
    Task<Result<CaptureTransactionResponse>> CaptureAsync(
        CaptureTransactionRequest request, 
        CancellationToken ct = default);
}

using Payment.Domain.Common;
using Payment.Domain.Models;

namespace Payment.Domain.Interfaces;

/// <summary>
/// Service for handling 3D Secure payment flows.
/// Manages initialization, callback processing, and completion of 3D Secure transactions.
/// </summary>
public interface IThreeDSecureService
{
    /// <summary>
    /// Initializes a 3D Secure payment flow.
    /// </summary>
    Task<Result<InitThreeDSecureResponse>> InitializeAsync(
        InitThreeDSecureRequest request, 
        CancellationToken ct = default);

    /// <summary>
    /// Initializes a 3D payment (alternative flow).
    /// </summary>
    Task<Result<InitThreeDSecureResponse>> Init3DPaymentAsync(
        Init3DPaymentRequest request, 
        CancellationToken ct = default);

    /// <summary>
    /// Processes the callback from the 3D Secure gateway after user authentication.
    /// </summary>
    Task<Result<Complete3DSecureResponse>> ProcessCallbackAsync(
        Complete3DSecureRequest request, 
        CancellationToken ct = default);

    /// <summary>
    /// Completes a 3D Secure transaction after successful authentication.
    /// </summary>
    Task<Result<Complete3DSecureResponse>> CompleteAsync(
        Complete3DSecureRequest request, 
        CancellationToken ct = default);
}

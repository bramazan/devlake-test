using System;
using System.Threading;
using System.Threading.Tasks;
using Payment.Contract.Common;
using Payment.Contract.V1.Payments;

namespace Payment.Application.Interfaces;

public interface IPaymentService
{
    Task<Result<PaymentResponse>> ProcessPaymentAsync(PaymentContractRequest request, CancellationToken ct = default);
    Task<Result<PaymentResponse>> GetPaymentStatusAsync(Guid transactionId, CancellationToken ct = default);
    Task<Result<InitThreeDSecureResponse>> InitThreeDSecureAsync(Guid transactionId, InitThreeDSecureRequest request, CancellationToken ct = default);
    Task<Result<InitThreeDSecureResponse>> Init3DPaymentAsync(Init3DPaymentRequest request, CancellationToken ct = default);
    Task<Result<ThreeDSecureCallbackResult>> ProcessThreeDSecureCallbackAsync(
        string sessionId, 
        string? mdStatus, 
        string? cavv, 
        string? eci, 
        string? xid, 
        string? md, // Added MD parameter
        string? hash, 
        CancellationToken ct = default);
    
    Task<Result<Complete3DSecureResponse>> Complete3DSecureAsync(Guid transactionId, CancellationToken ct = default);
    
    Task<Result<VoidTransactionResponse>> VoidTransactionAsync(
        Guid transactionId,
        string? reason,
        CancellationToken ct = default);
    
    Task<Result<CaptureTransactionResponse>> CaptureTransactionAsync(
        Guid transactionId,
        decimal? amount,
        string? currency,
        string? reason,
        CancellationToken ct = default);
    
    Task<Result<RefundTransactionResponse>> RefundTransactionAsync(
        Guid transactionId,
        decimal? amount,
        string? currency,
        string? reason,
        CancellationToken ct = default);
}


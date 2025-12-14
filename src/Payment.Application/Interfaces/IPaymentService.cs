using System;
using System.Threading;
using System.Threading.Tasks;
using Payment.Contract.Common;
using Payment.Contract.V1.Payments;

namespace Payment.Application.Interfaces;

public interface IPaymentService
{
    Task<Result<PaymentResponse>> ProcessPaymentAsync(PaymentRequest request, CancellationToken ct = default);
    Task<Result<PaymentResponse>> GetPaymentStatusAsync(Guid transactionId, CancellationToken ct = default);
}

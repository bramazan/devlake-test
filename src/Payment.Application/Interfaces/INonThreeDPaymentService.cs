using Payment.Contract.Common;
using ContractV1 = Payment.Contract.V1.Payments;

namespace Payment.Application.Interfaces;

public interface INonThreeDPaymentService
{
    Task<Result<ContractV1.PaymentResponse>> ProcessPaymentAsync(ContractV1.PaymentContractRequest request, CancellationToken ct = default);
    Task<Result<ContractV1.PaymentResponse>> GetPaymentStatusAsync(Guid transactionId, CancellationToken ct = default);
}

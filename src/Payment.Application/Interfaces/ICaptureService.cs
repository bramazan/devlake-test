using Payment.Contract.Common;
using ContractV1 = Payment.Contract.V1.Payments;

namespace Payment.Application.Interfaces;

public interface ICaptureService
{
    Task<Result<ContractV1.CaptureTransactionResponse>> CaptureTransactionAsync(Guid transactionId, decimal? amount, string? currency, string? reason, CancellationToken ct = default);
}

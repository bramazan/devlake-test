using Payment.Contract.Common;
using ContractV1 = Payment.Contract.V1.Payments;

namespace Payment.Application.Interfaces;

public interface IVoidService
{
    Task<Result<ContractV1.VoidTransactionResponse>> VoidTransactionAsync(Guid transactionId, string? reason, CancellationToken ct = default);
}

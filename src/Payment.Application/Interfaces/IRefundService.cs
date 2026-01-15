using Payment.Contract.Common;
using ContractV1 = Payment.Contract.V1.Payments;

namespace Payment.Application.Interfaces;

public interface IRefundService
{
    Task<Result<ContractV1.RefundTransactionResponse>> RefundTransactionAsync(
        Guid transactionId, 
        decimal? amount, 
        string? currency, 
        string? reason, 
        CancellationToken ct = default);
}

using Payment.Domain.Common;

namespace Payment.Domain.Interfaces;

public interface ILedgerService
{
    Task<Result<string>> RecordPaymentAsync(Guid transactionId, decimal amount, string currency);
}

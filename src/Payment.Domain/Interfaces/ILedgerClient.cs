using Payment.Domain.Common;

namespace Payment.Domain.Interfaces;

public interface ILedgerClient
{
    Task<Result<string>> CreateTransactionAsync(string ledgerName, object transaction);
    Task<Result<bool>> CheckHealthAsync();
}

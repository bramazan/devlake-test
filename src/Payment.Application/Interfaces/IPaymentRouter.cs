using Payment.Contract.Common;

namespace Payment.Application.Interfaces;

public interface IPaymentRouter
{
    Task<Result<string>> GetConnectorCodeAsync(string binNumber, CancellationToken cancellationToken = default);
}

using Payment.Contract.Common;

namespace Payment.Application.Interfaces;

public interface IPaymentRouter
{
    Task<Result<string>> GetConnectorCodeAsync(string binNumber, string? merchantId = null, CancellationToken cancellationToken = default);
}

using Payment.Contract.Common;

namespace Payment.Application.Interfaces;

public interface IPaymentRouter
{
    // Returns ConnectorCodes or null/failure
    Task<Result<IEnumerable<string>>> GetRoutesAsync(string binNumber, decimal amount, string currency, string? merchantId = null, CancellationToken cancellationToken = default);
}

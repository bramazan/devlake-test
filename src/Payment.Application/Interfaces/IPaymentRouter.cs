using Payment.Contract.Common;

namespace Payment.Application.Interfaces;

public interface IPaymentRouter
{
    // Returns ConnectorCodes or null/failure
    Task<Result<IEnumerable<string>>> GetRoutesAsync(string binNumber, string? merchantId = null, CancellationToken cancellationToken = default);
}

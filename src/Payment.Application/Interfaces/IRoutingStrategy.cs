using Payment.Contract.Common;

namespace Payment.Application.Interfaces;

public interface IRoutingStrategy
{
    // Higher number = Higher priority
    int Priority { get; }
    
    // Checks if strategy applies
    Task<bool> CanHandleAsync(string binNumber, string? merchantId, CancellationToken cancellationToken);

    // Returns ConnectorCode or null/failure
    Task<Result<IEnumerable<string>>> ExecuteAsync(string binNumber, string? merchantId, CancellationToken cancellationToken);
}

using Payment.Contract.Common;

namespace Payment.Application.Interfaces;

public interface IRoutingStrategy
{
    // Higher number = Higher priority
    int Priority { get; }
    
    // Checks if strategy applies
    Task<bool> CanHandleAsync(string binNumber, decimal amount, string currency, string? merchantId, CancellationToken cancellationToken);

    // Returns ConnectorCode or null/failure
    Task<Result<IEnumerable<string>>> ExecuteAsync(string binNumber, decimal amount, string currency, string? merchantId, CancellationToken cancellationToken);
}

using Payment.Domain.Entities;

namespace Payment.Domain.Interfaces;

public interface IBankConnector
{
    string BankName { get; }
    Task<bool> CheckHealthAsync(CancellationToken cancellationToken = default);
    // Other methods like Authorize, Capture, Refund, etc. would go here
}
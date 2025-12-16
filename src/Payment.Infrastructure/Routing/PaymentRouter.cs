using Payment.Application.Interfaces;
using Payment.Contract.Common;

namespace Payment.Infrastructure.Routing;

public class PaymentRouter : IPaymentRouter
{
    private readonly IEnumerable<IRoutingStrategy> _strategies;

    public PaymentRouter(IEnumerable<IRoutingStrategy> strategies)
    {
        _strategies = strategies;
    }

    public async Task<Result<IEnumerable<string>>> GetRoutesAsync(string binNumber, string? merchantId = null, CancellationToken cancellationToken = default)
    {
        var sortedStrategies = _strategies.OrderByDescending(s => s.Priority);

        foreach (var strategy in sortedStrategies)
        {
            if (await strategy.CanHandleAsync(binNumber, merchantId, cancellationToken))
            {
                var result = await strategy.ExecuteAsync(binNumber, merchantId, cancellationToken);
                if (result.IsSuccess && result.Value.Any())
                {
                    // Return the first successful list of candidates
                    return result;
                }
            }
        }

        return Result<IEnumerable<string>>.Failure("No suitable route found.", "Routing.NoRoute", "NotFound");
    }
}

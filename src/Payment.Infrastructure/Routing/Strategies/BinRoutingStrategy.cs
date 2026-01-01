using Payment.Application.Interfaces;
using Payment.Contract.Common;

namespace Payment.Infrastructure.Routing.Strategies;

public class BinRoutingStrategy : IRoutingStrategy
{
    private readonly IBinService _binService;
    private readonly Dictionary<string, string> _bankToConnectorMap = new()
    {
        { "0046", "Akbank" },
        { "0064", "IsBank" },
        { "0062", "Nestpay" },
        { "0015", "Vakifbank" },
        { "0134", "DenizBank" },
        { "0135", "Anadolubank" },
        { "0012", "Halkbank" }
    };

    public BinRoutingStrategy(IBinService binService)
    {
        _binService = binService;
    }

    public int Priority => 10;

    public Task<bool> CanHandleAsync(string binNumber, decimal amount, string currency, string? merchantId, CancellationToken cancellationToken)
    {
        return Task.FromResult(!string.IsNullOrWhiteSpace(binNumber) && binNumber.Length >= 6);
    }

    public async Task<Result<IEnumerable<string>>> ExecuteAsync(string binNumber, decimal amount, string currency, string? merchantId, CancellationToken cancellationToken)
    {
        var binResult = await _binService.GetBinInfoAsync(binNumber, cancellationToken);
        if (!binResult.IsSuccess || binResult.Value == null)
        {
            return Result<IEnumerable<string>>.Failure("Bin not found", "Routing.BinNotFound", "NotFound");
        }

        var bankCode = binResult.Value.BankCode;
        if (_bankToConnectorMap.TryGetValue(bankCode, out var connectorCode))
        {
            return Result<IEnumerable<string>>.Success(new[] { connectorCode });
        }

        return Result<IEnumerable<string>>.Failure($"No connector mapped for bank {bankCode}", "Routing.NoConnector", "Configuration");
    }
}

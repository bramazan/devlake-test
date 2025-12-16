using Payment.Application.Interfaces;
using Payment.Contract.Common;

namespace Payment.Infrastructure.Routing.Strategies;

public class BinRoutingStrategy : IRoutingStrategy
{
    private readonly IBinService _binService;
    // Simple Mapping for MVP. In real world, this would be a config or DB table.
    private readonly Dictionary<string, string> _bankToConnectorMap = new()
    {
        { "0046", "AKBANK" }, // Akbank
        { "0064", "ISBANK" }, // Isbank
        { "0062", "GARANTI" }, // Garanti
        { "0015", "VAKIF" }, // Vakif
        { "0111", "FINANS" }, // QNB
        { "0067", "YKB" } // Yapi Kredi
    };

    public BinRoutingStrategy(IBinService binService)
    {
        _binService = binService;
    }

    public int Priority => 10; // High priority (Specific rule)

    public async Task<bool> CanHandleAsync(string binNumber, decimal amount, string? merchantId, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(binNumber) || binNumber.Length < 6)
            return false;
        
        // We handle all valid BINs basically
        return true;
    }

    public async Task<Result<IEnumerable<string>>> ExecuteAsync(string binNumber, decimal amount, string? merchantId, CancellationToken cancellationToken)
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

        // Fallback or failure if bank not supported
        return Result<IEnumerable<string>>.Failure($"No connector mapped for bank {bankCode}", "Routing.NoConnector", "Configuration");
    }
}

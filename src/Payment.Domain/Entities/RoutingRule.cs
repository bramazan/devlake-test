using Payment.Domain.Common;

namespace Payment.Domain.Entities;

public class RoutingRule : BaseEntity
{
    public string Name { get; private set; }
    public string? MerchantId { get; private set; } // Null for Global
    public string BinNumber { get; private set; }
    public string TargetConnectorCode { get; private set; }
    public int Priority { get; private set; }
    public decimal? MinAmount { get; private set; }
    public decimal? MaxAmount { get; private set; }
    public string Currency { get; private set; } = "TRY";
    public bool IsActive { get; private set; }

    protected RoutingRule() { }

    public static RoutingRule Create(string name, string binNumber, string targetConnectorCode, int priority, string currency = "TRY", string? merchantId = null, decimal? minAmount = null, decimal? maxAmount = null)
    {
        if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Name cannot be empty");
        if (string.IsNullOrWhiteSpace(binNumber)) throw new ArgumentException("BinNumber cannot be empty");
        if (string.IsNullOrWhiteSpace(targetConnectorCode)) throw new ArgumentException("Connector Code cannot be empty");

        return new RoutingRule
        {
            Name = name,
            BinNumber = binNumber,
            TargetConnectorCode = targetConnectorCode,
            Priority = priority,
            Currency = currency,
            MerchantId = merchantId,
            MinAmount = minAmount,
            MaxAmount = maxAmount,
            IsActive = true
        };
    }

    public void Deactivate()
    {
        IsActive = false;
        UpdatedAt = DateTime.UtcNow;
    }
}

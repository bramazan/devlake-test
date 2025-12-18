namespace Payment.Infrastructure.Services.Ledger;

public class LedgerOptions
{
    public const string SectionName = "Ledger";
    
    public string BaseUrl { get; set; } = string.Empty;
    public string LedgerName { get; set; } = "odeal";
    public int TimeoutMs { get; set; } = 5000;
}

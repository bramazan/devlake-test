namespace Payment.Contract.V1.Merchants;

public class UpdateSplitRulesRequest
{
    public List<SplitRuleDto> Rules { get; set; } = new();
}

public class SplitRuleDto
{
    public int Type { get; set; }
    public decimal FixedAmount { get; set; }
    public decimal Percentage { get; set; }
    public string ReceiverRole { get; set; } = string.Empty;
}

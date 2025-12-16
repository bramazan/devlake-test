using Payment.Domain.Common;

public class CommissionRate : BaseEntity
{
    public string BankCode { get; set; } = string.Empty;
    public string? CardAssociation { get; set; } // Visa, Master
    public string? CardType { get; set; } // Credit, Debit
    public int Installment { get; set; } = 1;
    public decimal Rate { get; set; } // Percentage (e.g. 1.50)
    public decimal FixedFee { get; set; }
}

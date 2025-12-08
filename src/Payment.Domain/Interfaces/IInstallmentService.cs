using Payment.Domain.Enums;
using Payment.Domain.ValueObjects;

namespace Payment.Domain.Interfaces;

public interface IInstallmentService
{
    Task<InstallmentQueryResult?> GetInstallmentsAsync(string binNumber, Money price, CancellationToken cancellationToken = default);
}

/// <summary>
/// DTO for installment query results - used for read operations (not a DB entity)
/// </summary>
public class InstallmentQueryResult
{
    public string BinNumber { get; set; } = string.Empty;
    public Money Price { get; set; } = default!;
    public CardType CardType { get; set; }
    public CardAssociation CardAssociation { get; set; }
    public CardBrand CardBrand { get; set; }
    public string BankName { get; set; } = string.Empty;
    public string BankCode { get; set; } = string.Empty;
    public bool Force3ds { get; set; }
    public bool IsCommercial { get; set; }
    public List<InstallmentOptionResult> InstallmentOptions { get; set; } = new();
}

public class InstallmentOptionResult
{
    public int InstallmentNumber { get; set; }
    public Money InstallmentPrice { get; set; } = default!;
    public Money TotalPrice { get; set; } = default!;
}
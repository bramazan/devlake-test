using Payment.Domain.Common;
using Payment.Domain.Enums;

namespace Payment.Domain.Entities;

/// <summary>
/// Installment configuration for a specific BIN and bank
/// </summary>
public class InstallmentInfo : BaseEntity
{
    public string BinPrefix { get; private set; } = string.Empty;
    public string BankCode { get; private set; } = string.Empty;
    public string BankName { get; private set; } = string.Empty;
    public CardType CardType { get; private set; }
    public CardAssociation CardAssociation { get; private set; }
    public bool Force3ds { get; private set; }
    public bool IsCommercial { get; private set; }
    public bool IsActive { get; private set; }
    
    private readonly List<InstallmentOption> _installmentOptions = new();
    public IReadOnlyCollection<InstallmentOption> InstallmentOptions => _installmentOptions.AsReadOnly();

    private InstallmentInfo() { } // For EF Core

    public InstallmentInfo(string binPrefix, string bankCode, string bankName,
        CardType cardType, CardAssociation cardAssociation, bool force3ds, bool isCommercial)
    {
        BinPrefix = binPrefix;
        BankCode = bankCode;
        BankName = bankName;
        CardType = cardType;
        CardAssociation = cardAssociation;
        Force3ds = force3ds;
        IsCommercial = isCommercial;
        IsActive = true;
    }

    public void AddInstallmentOption(int installmentNumber, decimal interestRate, decimal commissionRate)
    {
        var option = new InstallmentOption(Id, installmentNumber, interestRate, commissionRate);
        _installmentOptions.Add(option);
        UpdatedAt = DateTime.UtcNow;
    }

    public void Activate()
    {
        IsActive = true;
        UpdatedAt = DateTime.UtcNow;
    }
    
    public void Deactivate()
    {
        IsActive = false;
        UpdatedAt = DateTime.UtcNow;
    }
}

/// <summary>
/// Installment option with interest and commission rates
/// </summary>
public class InstallmentOption : BaseEntity
{
    public Guid InstallmentInfoId { get; private set; }
    public int InstallmentNumber { get; private set; }
    public decimal InterestRate { get; private set; }
    public decimal CommissionRate { get; private set; }

    private InstallmentOption() { } // For EF Core

    public InstallmentOption(Guid installmentInfoId, int installmentNumber,
        decimal interestRate, decimal commissionRate)
    {
        InstallmentInfoId = installmentInfoId;
        InstallmentNumber = installmentNumber;
        InterestRate = interestRate;
        CommissionRate = commissionRate;
    }

    public void Update(decimal interestRate, decimal commissionRate)
    {
        InterestRate = interestRate;
        CommissionRate = commissionRate;
        UpdatedAt = DateTime.UtcNow;
    }
}
using Payment.Domain.Common;
using Payment.Domain.Enums;

namespace Payment.Domain.Entities;

/// <summary>
/// Installment configurations per BIN/connector.
/// Options stored as JSONB for flexibility.
/// </summary>
public class InstallmentInfo : BaseEntity
{
    public Guid ConnectorId { get; private set; }
    
    public int BinPrefix { get; private set; }  // 8-digit BIN prefix for matching
    public CardBrand? CardBrand { get; private set; }
    public bool IsCommercial { get; private set; }
    
    // Installment options as JSONB array for flexibility
    public string Options { get; private set; } = "[]";
    
    public bool IsActive { get; private set; } = true;
    
    // Navigation
    public Connector Connector { get; private set; } = null!;

    private InstallmentInfo() { } // For EF Core

    public InstallmentInfo(
        Guid connectorId,
        int binPrefix,
        CardBrand? cardBrand = null,
        bool isCommercial = false,
        string options = "[]")
    {
        ConnectorId = connectorId;
        BinPrefix = binPrefix;
        CardBrand = cardBrand;
        IsCommercial = isCommercial;
        Options = options;
        IsActive = true;
    }
    
    public void Update(int binPrefix, CardBrand? cardBrand, bool isCommercial, string options)
    {
        BinPrefix = binPrefix;
        CardBrand = cardBrand;
        IsCommercial = isCommercial;
        Options = options;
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
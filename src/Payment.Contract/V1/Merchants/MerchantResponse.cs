namespace Payment.Contract.V1.Merchants;

public record MerchantResponse(
    Guid Id,
    string Name,
    string TaxId,
    string Mcc,
    string Email,
    string ContactPhone,
    string City,
    string? District,
    string Address,
    bool IsMarketplace,
    string? Url,
    string? Settings,
    int Status,
    bool IsActive,
    DateTime CreatedAt,
    DateTime? UpdatedAt,
    Guid? ParentId = null
);
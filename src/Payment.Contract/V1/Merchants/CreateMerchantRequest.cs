namespace Payment.Contract.V1.Merchants;

public record CreateMerchantRequest(
    string Name,
    string TaxId,
    string Email,
    string ContactPhone,
    string Mcc,
    string City,
    string? District,
    string Address,
    bool IsMarketplace,
    string? Url
);
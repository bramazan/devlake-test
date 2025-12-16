namespace Payment.Contract.V1.Merchants;

public record UpdateMerchantRequest(
    Guid Id,
    string Name,
    string Email,
    string ContactPhone,
    string City,
    string? District,
    string Address,
    string? Url,
    string? Settings,
    int Status,
    bool IsActive
);
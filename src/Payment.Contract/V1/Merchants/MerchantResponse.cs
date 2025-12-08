namespace Payment.Contract.V1.Merchants;

public record MerchantResponse(
    Guid Id,
    string Name,
    string TaxId,
    string Email,
    string ContactPhone,
    string Address,
    int Status,
    bool IsActive,
    string? Settings,
    DateTime CreatedAt,
    DateTime? UpdatedAt
);
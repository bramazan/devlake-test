using Payment.Domain.Enums;
using Payment.Domain.ValueObjects;

namespace Payment.Contract.V1.Installments;

public record InstallmentResponse(
    string BinNumber,
    decimal Price,
    string Currency, // ISO currency code
    string BankName,
    string BankCode,
    CardType CardType,
    CardAssociation CardAssociation,
    CardBrand CardBrand,
    bool Force3ds,
    bool IsCommercial,
    List<InstallmentOptionResponse> InstallmentOptions
);

public record InstallmentOptionResponse(
    int InstallmentNumber,
    decimal InstallmentAmount,
    decimal TotalAmount
);
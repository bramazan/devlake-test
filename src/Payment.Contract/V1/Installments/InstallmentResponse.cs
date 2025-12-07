using Payment.Domain.Enums;

namespace Payment.Contract.V1.Installments;

public record InstallmentResponse(
    string BinNumber,
    decimal Price,
    string Currency,
    CardType CardType,
    CardAssociation CardAssociation,
    CardBrand CardBrand,
    string BankName,
    string BankCode,
    bool Force3ds,
    bool IsCommercial,
    List<InstallmentOption> InstallmentOptions
);

public record InstallmentOption(
    int InstallmentNumber,
    decimal InstallmentPrice,
    decimal TotalPrice
);
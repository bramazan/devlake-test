using Payment.Domain.Enums;

namespace Payment.Contract.V1.Bins;

public record BinResponse(
    string BinNumber,
    string BankName,
    string BankCode,
    CardType CardType,
    CardAssociation CardAssociation,
    CardBrand CardBrand,
    bool IsCommercial
);
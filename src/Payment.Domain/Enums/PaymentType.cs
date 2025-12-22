namespace Payment.Domain.Enums;

/// <summary>
/// Payment method type.
/// Note: 3D Secure mode is now tracked via is_3d_secure boolean and SecureType enum.
/// </summary>
public enum PaymentType
{
    Card = 0,           // DB: CARD - Credit/Debit card payment
    Wallet = 1,         // DB: WALLET - Digital wallet payment
    BkmExpress = 2,     // DB: BKM_EXPRESS - BKM Express payment
    BankTransfer = 3    // DB: BANK_TRANSFER - Bank transfer/EFT
}

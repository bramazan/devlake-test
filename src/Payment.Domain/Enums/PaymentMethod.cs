namespace Payment.Domain.Enums;

public enum PaymentMethod
{
    CreditCard,     // DB: CREDIT_CARD
    DebitCard,      // DB: DEBIT_CARD
    PrepaidCard,    // DB: PREPAID_CARD
    Wallet          // DB: WALLET
}

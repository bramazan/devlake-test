namespace Payment.Domain.Enums;

public enum AddressType
{
    Billing,    // DB: BILLING - Fatura adresi
    Shipping,   // DB: SHIPPING - Teslimat adresi
    Merchant    // DB: MERCHANT - Merchant address
}

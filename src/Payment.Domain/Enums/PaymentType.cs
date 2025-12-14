namespace Payment.Domain.Enums;

public enum PaymentType
{
    Non3D,          // DB: NON_3D - 3D Secure olmadan
    ThreeDPay,      // DB: THREE_D_PAY - 3D Pay modeli
    ThreeDHost,     // DB: THREE_D_HOST - 3D Host modeli
    ThreeDModel,    // DB: THREE_D_MODEL - 3D Model (tam kontrol)
    Recurring,      // DB: RECURRING - Tekrarlayan ödeme
    Link            // DB: LINK - Ödeme linki
}

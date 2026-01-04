namespace Payment.Contract.Common;

public static class ErrorCodes
{
    // General
    public const string GeneralError = "GENERAL_ERROR";
    public const string NotFound = "NOT_FOUND";
    public const string ValidationError = "VALIDATION_ERROR";
    public const string SystemError = "SYSTEM_ERROR";
    public const string ConfigurationError = "CONFIGURATION_ERROR";
    public const string NoConnectorAvailable = "NO_CONNECTOR_AVAILABLE";

    // Payment
    public const string PaymentInsufficientFunds = "PAYMENT_INSUFFICIENT_FUNDS";
    public const string PaymentFailed = "PAYMENT_FAILED";
    public const string PaymentDeclined = "PAYMENT_DECLINED";
    public const string PaymentCancelled = "PAYMENT_CANCELLED";
    public const string PaymentExpired = "PAYMENT_EXPIRED";
    public const string PaymentFraud = "PAYMENT_FRAUD";
    public const string PaymentSystemError = "PAYMENT_SYSTEM_ERROR";
    public const string PaymentInvalidTransaction = "PAYMENT_INVALID_TRANSACTION";
    
    // Validation
    public const string ValidationInvalidCard = "VALIDATION_INVALID_CARD";
    public const string ValidationInvalidAmount = "VALIDATION_INVALID_AMOUNT";
    public const string InvalidRequest = "INVALID_REQUEST";
    public const string MerchantNotFound = "MERCHANT_NOT_FOUND";
    public const string TransactionNotFound = "TRANSACTION_NOT_FOUND";
    public const string CurrencyNotSupported = "CURRENCY_NOT_SUPPORTED";
    
    // 3D Secure
    public const string InvalidStatus = "INVALID_STATUS";
    public const string SessionNotFound = "SESSION_NOT_FOUND";
    public const string SessionExpired = "SESSION_EXPIRED";
    public const string ThreeDSVerificationFailed = "3DS_VERIFICATION_FAILED";
    
    // DCC (Dynamic Currency Conversion)
    public const string DccNotEnabledForMerchant = "DCC_NOT_ENABLED_FOR_MERCHANT";
    public const string DccCurrencyNotSupported = "DCC_CURRENCY_NOT_SUPPORTED";
    public const string DccRateServiceUnavailable = "DCC_RATE_SERVICE_UNAVAILABLE";
    public const string DccOfferExpired = "DCC_OFFER_EXPIRED";
    public const string DccInvalidSpreadRate = "DCC_INVALID_SPREAD_RATE";
    public const string DccSameCurrency = "DCC_SAME_CURRENCY";
}

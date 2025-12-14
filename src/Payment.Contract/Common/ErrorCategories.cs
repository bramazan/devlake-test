namespace Payment.Contract.Common;

public static class ErrorCategories
{
    public const string Validation = "VALIDATION";
    public const string PaymentError = "PAYMENT_ERROR";
    public const string ConnectorError = "CONNECTOR_ERROR";
    public const string SystemError = "SYSTEM_ERROR";
    public const string NotFound = "NOT_FOUND";
}

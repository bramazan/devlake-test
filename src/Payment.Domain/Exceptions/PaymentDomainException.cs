namespace Payment.Domain.Exceptions;

public abstract class PaymentDomainException : Exception
{
    public string ErrorCode { get; }
    public string ErrorCategory { get; }
    public object? Details { get; }

    protected PaymentDomainException(string message, string errorCode, string errorCategory, object? details = null) 
        : base(message)
    {
        ErrorCode = errorCode;
        ErrorCategory = errorCategory;
        Details = details;
    }

    protected PaymentDomainException(string message, string errorCode, string errorCategory, Exception innerException, object? details = null) 
        : base(message, innerException)
    {
        ErrorCode = errorCode;
        ErrorCategory = errorCategory;
        Details = details;
    }
}

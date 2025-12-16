using Payment.Domain.Exceptions;

namespace Payment.Domain.Exceptions;

public class ValidationException : PaymentDomainException
{
    public const string DefaultCategory = "VALIDATION";
    public const string DefaultCode = "VALIDATION_ERROR";

    public ValidationException(string message, object? details = null) 
        : base(message, DefaultCode, DefaultCategory, details)
    {
    }

    public ValidationException(string message, string errorCode, object? details = null) 
        : base(message, errorCode, DefaultCategory, details)
    {
    }
}

public class NotFoundException : PaymentDomainException
{
    public const string DefaultCategory = "NOT_FOUND";
    public const string DefaultCode = "RESOURCE_NOT_FOUND";

    public NotFoundException(string message, string? code = null) 
        : base(message, code ?? DefaultCode, DefaultCategory)
    {
    }
}

public class PaymentException : PaymentDomainException
{
    public const string DefaultCategory = "PAYMENT_ERROR";
    public const string DefaultCode = "PAYMENT_FAILED";

    public PaymentException(string message, string? code = null, object? details = null) 
        : base(message, code ?? DefaultCode, DefaultCategory, details)
    {
    }
}

public class ConnectorException : PaymentDomainException
{
    public const string DefaultCategory = "CONNECTOR_ERROR";
    public const string DefaultCode = "CONNECTOR_FAILED";

    public ConnectorException(string message, string? code = null, Exception? innerException = null) 
        : base(message, code ?? DefaultCode, DefaultCategory, innerException)
    {
    }
}

public class SystemException : PaymentDomainException
{
    public const string DefaultCategory = "SYSTEM_ERROR";
    public const string DefaultCode = "INTERNAL_ERROR";

    public SystemException(string message, Exception? innerException = null) 
        : base(message, DefaultCode, DefaultCategory, innerException)
    {
    }
}

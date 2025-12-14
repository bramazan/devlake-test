namespace Payment.Contract.Common;

public class Result
{
    public bool IsSuccess { get; }
    public bool IsFailure => !IsSuccess;
    public string? Error { get; }
    public string? ErrorCode { get; }
    public string? ErrorCategory { get; }
    public List<string> Errors { get; } = new();

    protected Result(bool isSuccess, string? error = null, List<string>? errors = null, string? errorCode = null, string? errorCategory = null)
    {
        IsSuccess = isSuccess;
        Error = error;
        ErrorCode = errorCode;
        ErrorCategory = errorCategory;
        if (errors != null)
        {
            Errors = errors;
        }
    }

    public static Result Success() => new(true);
    public static Result Failure(string error) => new(false, error);
    public static Result Failure(string error, string errorCode, string category) => new(false, error, null, errorCode, category);
    public static Result Failure(List<string> errors) => new(false, null, errors);
}

public class Result<T> : Result
{
    public T? Value { get; }

    protected Result(T? value, bool isSuccess, string? error = null, List<string>? errors = null, string? errorCode = null, string? errorCategory = null)
        : base(isSuccess, error, errors, errorCode, errorCategory)
    {
        Value = value;
    }

    public static Result<T> Success(T value) => new(value, true);
    public static new Result<T> Failure(string error) => new(default, false, error);
    public static new Result<T> Failure(List<string> errors) => new(default, false, null, errors);
    
    public static Result<T> Failure(string error, string errorCode, string category) => 
        new(default, false, error, null, errorCode, category);

    public static Result<T> ValidationError(string message) => 
        Failure(message, ErrorCodes.ValidationError, ErrorCategories.Validation);

    public static Result<T> NotFound(string message) => 
        Failure(message, ErrorCodes.NotFound, ErrorCategories.NotFound);

    public static Result<T> ConnectorError(string message, string connectorCode) => 
        Failure(message, connectorCode, ErrorCategories.ConnectorError);
}

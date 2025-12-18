namespace Payment.Domain.Common;

public class Result
{
    public bool IsSuccess { get; }
    public bool IsFailure => !IsSuccess;
    public string? ErrorMessage { get; }
    public string? ErrorCode { get; }

    protected Result(bool isSuccess, string? errorMessage = null, string? errorCode = null)
    {
        IsSuccess = isSuccess;
        ErrorMessage = errorMessage;
        ErrorCode = errorCode;
    }

    public static Result Success() => new(true);
    public static Result Failure(string errorCode, string errorMessage) => new(false, errorMessage, errorCode);
}

public class Result<T> : Result
{
    public T? Data { get; }

    protected Result(T? data, bool isSuccess, string? errorMessage = null, string? errorCode = null)
        : base(isSuccess, errorMessage, errorCode)
    {
        Data = data;
    }

    public static Result<T> Success(T data) => new(data, true);
    public static new Result<T> Failure(string errorCode, string errorMessage) => new(default, false, errorMessage, errorCode);
}

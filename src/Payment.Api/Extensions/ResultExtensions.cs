using Microsoft.AspNetCore.Mvc;
using Payment.Contract.Common;

namespace Payment.Api.Extensions;

/// <summary>
/// Extension methods for Result types to convert to IActionResult.
/// Reduces repetitive error handling code in controllers.
/// </summary>
public static class ResultExtensions
{
    /// <summary>
    /// Converts a Result&lt;T&gt; to an appropriate IActionResult based on success/failure status.
    /// </summary>
    /// <typeparam name="T">The type of the result value</typeparam>
    /// <param name="result">The result to convert</param>
    /// <returns>
    /// 200 OK with value if successful,
    /// 404 NotFound if ErrorCategory is "NotFound",
    /// 422 UnprocessableEntity if ErrorCategory is "Validation",
    /// 400 BadRequest for all other errors
    /// </returns>
    public static IActionResult ToActionResult<T>(this Result<T> result)
    {
        if (result.IsSuccess)
            return new OkObjectResult(result.Value);

        var errorResponse = new ErrorResponse
        {
            ErrorCode = result.ErrorCode,
            Message = result.Error
        };

        return result.ErrorCategory switch
        {
            ErrorCategories.NotFound => new NotFoundObjectResult(errorResponse),
            ErrorCategories.Validation => new UnprocessableEntityObjectResult(errorResponse),
            _ => new BadRequestObjectResult(errorResponse)
        };
    }

    /// <summary>
    /// Converts a Result&lt;T&gt; to a CreatedAtAction result for POST endpoints.
    /// </summary>
    public static IActionResult ToCreatedResult<T>(
        this Result<T> result, 
        ControllerBase controller,
        string actionName,
        Func<T, object> routeValuesFactory)
    {
        if (!result.IsSuccess)
            return result.ToActionResult();

        var routeValues = routeValuesFactory(result.Value!);
        return controller.CreatedAtAction(actionName, routeValues, result.Value);
    }
}

/// <summary>
/// Standard error response format for API errors.
/// </summary>
public class ErrorResponse
{
    public string? ErrorCode { get; init; }
    public string? Message { get; init; }
}

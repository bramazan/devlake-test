using System.Diagnostics;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Http.Features;
using Payment.Contract.Common;
using Payment.Domain.Exceptions;

namespace Payment.Api.Infrastructure;

public class GlobalExceptionHandler : IExceptionHandler
{
    private readonly ILogger<GlobalExceptionHandler> _logger;

    public GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger)
    {
        _logger = logger;
    }

    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        var traceId = Activity.Current?.Id ?? httpContext.TraceIdentifier;

        var (statusCode, errorResponse) = MapExceptionToResponse(exception, httpContext, traceId);

        _logger.LogError(
            exception, 
            "Exception occurred. TraceId: {TraceId}, Type: {ExceptionType}, Code: {ErrorCode}", 
            traceId, 
            exception.GetType().Name, 
            errorResponse.Code);

        httpContext.Response.StatusCode = statusCode;
        
        await httpContext.Response.WriteAsJsonAsync(errorResponse, cancellationToken);

        return true;
    }

    private static (int StatusCode, PaymentErrorResponse Response) MapExceptionToResponse(
        Exception exception, 
        HttpContext httpContext, 
        string traceId)
    {
        return exception switch
        {
            ValidationException ex => (StatusCodes.Status400BadRequest, new PaymentErrorResponse(
                Type: ex.ErrorCategory,
                Code: ex.ErrorCode,
                Title: "Validation Failed",
                Status: StatusCodes.Status400BadRequest,
                Detail: ex.Message,
                Instance: httpContext.Request.Path,
                TraceId: traceId,
                Errors: ex.Details as IEnumerable<PaymentFieldError>
            )),
            
            NotFoundException ex => (StatusCodes.Status404NotFound, new PaymentErrorResponse(
                Type: ex.ErrorCategory,
                Code: ex.ErrorCode,
                Title: "Resource Not Found",
                Status: StatusCodes.Status404NotFound,
                Detail: ex.Message,
                Instance: httpContext.Request.Path,
                TraceId: traceId
            )),

            PaymentException ex => (StatusCodes.Status422UnprocessableEntity, new PaymentErrorResponse(
                Type: ex.ErrorCategory,
                Code: ex.ErrorCode,
                Title: "Payment Processing Error",
                Status: StatusCodes.Status422UnprocessableEntity,
                Detail: ex.Message,
                Instance: httpContext.Request.Path,
                TraceId: traceId
            )),

            ConnectorException ex => (StatusCodes.Status502BadGateway, new PaymentErrorResponse(
                Type: ex.ErrorCategory,
                Code: ex.ErrorCode,
                Title: "Connector Error",
                Status: StatusCodes.Status502BadGateway,
                Detail: ex.Message,
                Instance: httpContext.Request.Path,
                TraceId: traceId
            )),

            PaymentDomainException ex => (StatusCodes.Status500InternalServerError, new PaymentErrorResponse(
                Type: ex.ErrorCategory,
                Code: ex.ErrorCode,
                Title: "Domain Error",
                Status: StatusCodes.Status500InternalServerError,
                Detail: ex.Message,
                Instance: httpContext.Request.Path,
                TraceId: traceId
            )),

            _ => (StatusCodes.Status500InternalServerError, new PaymentErrorResponse(
                Type: "SYSTEM_ERROR",
                Code: "INTERNAL_ERROR",
                Title: "Internal Server Error",
                Status: StatusCodes.Status500InternalServerError,
                Detail: "An unexpected error occurred.",
                Instance: httpContext.Request.Path,
                TraceId: traceId
            ))
        };
    }
}
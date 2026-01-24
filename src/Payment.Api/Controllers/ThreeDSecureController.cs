using Asp.Versioning;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Payment.Application.Features.Payments.Commands.ProcessThreeDSecureCallback;

namespace Payment.Api.Controllers;

[ApiController]
[ApiVersion("1.0")]
[Route("v{version:apiVersion}/3ds")]
public class ThreeDSecureController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ILogger<ThreeDSecureController> _logger;

    public ThreeDSecureController(IMediator mediator, ILogger<ThreeDSecureController> logger)
    {
        _mediator = mediator;
        _logger = logger;
    }

    /// <summary>
    /// 3D Secure callback endpoint - receives bank 3DS verification result
    /// </summary>
    [HttpPost("callback/{sessionId}")]
    [Consumes("application/x-www-form-urlencoded")]
    public async Task<IActionResult> HandleCallback(
        string sessionId, 
        [FromForm] ThreeDSecureCallbackFormData formData, 
        CancellationToken ct)
    {
        _logger.LogInformation("3DS Callback received: SessionId={SessionId}, mdStatus={MdStatus}", 
            sessionId, formData.MdStatus);

        var command = new ProcessThreeDSecureCallbackCommand(sessionId, formData);
        var result = await _mediator.Send(command, ct);

        if (!result.IsSuccess)
        {
            _logger.LogWarning("3DS Callback failed: SessionId={SessionId}, Error={Error}", 
                sessionId, result.Error);
            
            // Still redirect to merchant with error info
            var errorRedirectUrl = $"{result.Value?.RedirectUrl ?? "/error"}?status=failed&errorCode={result.ErrorCode}&transactionId={result.Value?.TransactionId}";
            return Redirect(errorRedirectUrl);
        }

        var successRedirectUrl = $"{result.Value!.RedirectUrl}?status=success&transactionId={result.Value.TransactionId}";
        return Redirect(successRedirectUrl);
    }
}

/// <summary>
/// Form data from bank 3DS callback
/// </summary>
public class ThreeDSecureCallbackFormData
{
    [FromForm(Name = "md")]
    public string? MD { get; set; }
    
    [FromForm(Name = "PaRes")]
    public string? PaRes { get; set; }
    
    [FromForm(Name = "mdStatus")]
    public string? MdStatus { get; set; }
    
    [FromForm(Name = "xid")]
    public string? Xid { get; set; }
    
    [FromForm(Name = "cavv")]
    public string? Cavv { get; set; }
    
    [FromForm(Name = "eci")]
    public string? Eci { get; set; }
    
    [FromForm(Name = "hash")]
    public string? Hash { get; set; }
}

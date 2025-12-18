using MediatR;
using Microsoft.AspNetCore.Mvc;
using Asp.Versioning;
using Payment.Contract.Common;
using Payment.Application.Features.PaymentLinks.Commands.CancelPaymentLink;
using Payment.Application.Features.PaymentLinks.Commands.CreatePaymentLink;
using Payment.Application.Features.PaymentLinks.Queries.GetPaymentLink;

namespace Payment.Api.Controllers.v1;

[ApiVersion("1.0")]
[Route("v{version:apiVersion}/payment-links")]
[ApiController]
public class PaymentLinksController : ControllerBase
{
    private readonly ISender _sender;

    public PaymentLinksController(ISender sender)
    {
        _sender = sender;
    }

    [HttpPost]
    [ProducesResponseType(typeof(CreatePaymentLinkDto), StatusCodes.Status200OK)]
    public async Task<IActionResult> Create([FromBody] CreatePaymentLinkCommand command)
    {
        var result = await _sender.Send(command);
        return Result(result);
    }

    [HttpGet("{token}")]
    [ProducesResponseType(typeof(CreatePaymentLinkDto), StatusCodes.Status200OK)]
    public async Task<IActionResult> Get(string token)
    {
        var result = await _sender.Send(new GetPaymentLinkQuery(token));
        return Result(result);
    }

    [HttpPost("{id}/cancel")]
    [ProducesResponseType(typeof(bool), StatusCodes.Status200OK)]
    public async Task<IActionResult> Cancel(Guid id, [FromQuery] Guid merchantId)
    {
        var result = await _sender.Send(new CancelPaymentLinkCommand(id, merchantId));
        return Result(result);
    }
    
    private IActionResult Result<T>(Result<T> result)
    {
        if (result.IsSuccess)
        {
            return Ok(result.Value);
        }

        // Mapping similar to PaymentsController
        if (result.ErrorCategory == "NotFound")
        {
             return NotFound(new { ErrorCode = result.ErrorCode, Message = result.Error });
        }
        
        return BadRequest(new { ErrorCode = result.ErrorCode, Message = result.Error });
    }
}

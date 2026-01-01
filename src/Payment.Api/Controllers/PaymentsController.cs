using Asp.Versioning;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Payment.Application.Features.Payments.Commands.Complete3DSecure;
using Payment.Application.Features.Payments.Commands.ConfirmDcc;
using Payment.Application.Features.Payments.Commands.CreatePayment;
using Payment.Application.Features.Payments.Commands.InitThreeDSecure;
using Payment.Application.Features.Payments.Queries.GetPayment;
using Payment.Contract.V1.Payments;

namespace Payment.Api.Controllers;

[ApiController]
[ApiVersion("1.0")]
[Route("v{version:apiVersion}/payments")]
public class PaymentsController : ControllerBase
{
    private readonly IMediator _mediator;

    public PaymentsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost]
    [ProducesResponseType(typeof(PaymentResponse), 200)]
    [ProducesResponseType(typeof(PaymentResponse), 400)]
    public async Task<IActionResult> CreatePayment([FromBody] PaymentContractRequest request, CancellationToken ct)
    {
        var command = new CreatePaymentCommand(request);
        var result = await _mediator.Send(command, ct);
        return result.IsSuccess ? Ok(result.Value) : BadRequest(result.Error);
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(PaymentResponse), 200)]
    [ProducesResponseType(404)]
    public async Task<IActionResult> GetPayment(Guid id, CancellationToken ct)
    {
        var query = new GetPaymentQuery(id);
        var result = await _mediator.Send(query, ct);
        return result.IsSuccess ? Ok(result.Value) : NotFound(result.Error);
    }

    /// <summary>
    /// Initialize 3D Secure flow for an existing transaction
    /// </summary>
    [HttpPost("{id:guid}/3ds/init")]
    [ProducesResponseType(typeof(InitThreeDSecureResponse), 200)]
    [ProducesResponseType(typeof(InitThreeDSecureResponse), 400)]
    [ProducesResponseType(404)]
    public async Task<IActionResult> InitThreeDSecure(Guid id, [FromBody] InitThreeDSecureRequest request, CancellationToken ct)
    {
        var command = new InitThreeDSecureCommand(id, request);
        var result = await _mediator.Send(command, ct);
        
        if (!result.IsSuccess)
        {
            return result.ErrorCategory == "NotFound" 
                ? NotFound(new { ErrorCode = result.ErrorCode, Message = result.Error }) 
                : BadRequest(new { ErrorCode = result.ErrorCode, Message = result.Error });
        }
        
        return Ok(result.Value);
    }

    /// <summary>
    /// Initialize a new payment flow with 3D Secure in a single step.
    /// Creates the transaction and returns the 3D Secure redirect content (HTML).
    /// </summary>
    [HttpPost("3d-init")]
    [ProducesResponseType(typeof(InitThreeDSecureResponse), 200)]
    [ProducesResponseType(typeof(InitThreeDSecureResponse), 400)]
    public async Task<IActionResult> Init3DPayment([FromBody] Init3DPaymentRequest request, CancellationToken ct)
    {
        var command = new Application.Features.Payments.Commands.Init3DPayment.Init3DPaymentCommand(request);
        var result = await _mediator.Send(command, ct);
        
        if (!result.IsSuccess)
        {
            return result.ErrorCategory == "NotFound" 
                ? NotFound(new { ErrorCode = result.ErrorCode, Message = result.Error }) 
                : BadRequest(new { ErrorCode = result.ErrorCode, Message = result.Error });
        }
        
        return Ok(result.Value);
    }

    /// <summary>
    /// Complete 3D Secure payment after successful bank verification.
    /// Must be called after 3DS callback has verified the transaction (status = ThreeDCompleted).
    /// </summary>
    [HttpPost("{id:guid}/3ds/complete")]
    [ProducesResponseType(typeof(Complete3DSecureResponse), 200)]
    [ProducesResponseType(typeof(Complete3DSecureResponse), 400)]
    [ProducesResponseType(404)]
    public async Task<IActionResult> Complete3DSecure(Guid id, CancellationToken ct)
    {
        var command = new Complete3DSecureCommand(id);
        var result = await _mediator.Send(command, ct);
        
        if (!result.IsSuccess)
        {
            return result.ErrorCategory == "NotFound" 
                ? NotFound(new { ErrorCode = result.ErrorCode, Message = result.Error }) 
                : BadRequest(new { ErrorCode = result.ErrorCode, Message = result.Error });
        }
        
        return Ok(result.Value);
    }

    /// <summary>
    /// Confirm or reject a DCC (Dynamic Currency Conversion) offer for a transaction.
    /// Allows cardholder to choose between merchant currency and cardholder's card currency.
    /// </summary>
    [HttpPost("{id:guid}/confirm-dcc")]
    [ProducesResponseType(typeof(bool), 200)]
    [ProducesResponseType(400)]
    [ProducesResponseType(404)]
    public async Task<IActionResult> ConfirmDcc(Guid id, [FromBody] ConfirmDccRequest request, CancellationToken ct)
    {
        var command = new ConfirmDccCommand(id, request.AcceptDcc);
        var result = await _mediator.Send(command, ct);
        
        if (!result.IsSuccess)
        {
            return result.ErrorCategory == "NotFound" 
                ? NotFound(new { ErrorCode = result.ErrorCode, Message = result.Error }) 
                : BadRequest(new { ErrorCode = result.ErrorCode, Message = result.Error });
        }
        
        return Ok(new { Accepted = result.Value });
    }

    /// <summary>
    /// Void/Cancel a transaction before end of day (24 hours)
    /// </summary>
    [HttpPost("{id:guid}/void")]
    [ProducesResponseType(typeof(VoidTransactionResponse), 200)]
    [ProducesResponseType(typeof(VoidTransactionResponse), 400)]
    [ProducesResponseType(404)]
    public async Task<IActionResult> VoidTransaction(Guid id, [FromBody] VoidTransactionRequest request, CancellationToken ct)
    {
        var command = new Application.Features.Payments.Commands.VoidTransaction.VoidTransactionCommand(
            id,
            request.Reason,
            request.Metadata);

        var result = await _mediator.Send(command, ct);

        if (!result.IsSuccess)
        {
            return result.ErrorCategory == "NotFound" 
                ? NotFound(new { ErrorCode = result.ErrorCode, Message = result.Error }) 
                : BadRequest(new { ErrorCode = result.ErrorCode, Message = result.Error });
        }

        return Ok(result.Value);
    }

    /// <summary>
    /// Refund a completed transaction (full or partial)
    /// </summary>
    [HttpPost("{id:guid}/refund")]
    [ProducesResponseType(typeof(RefundTransactionResponse), 200)]
    [ProducesResponseType(typeof(RefundTransactionResponse), 400)]
    [ProducesResponseType(404)]
    public async Task<IActionResult> RefundTransaction(Guid id, [FromBody] RefundTransactionRequest request, CancellationToken ct)
    {
        var command = new Application.Features.Payments.Commands.RefundTransaction.RefundTransactionCommand(
            id,
            request.Amount?.Amount,
            request.Reason,
            request.Metadata);

        var result = await _mediator.Send(command, ct);

        if (!result.IsSuccess)
        {
            return result.ErrorCategory == "NotFound" 
                ? NotFound(new { ErrorCode = result.ErrorCode, Message = result.Error }) 
                : BadRequest(new { ErrorCode = result.ErrorCode, Message = result.Error });
        }

        return Ok(result.Value);
    }

    /// <summary>
    /// Capture a pre-authorized transaction (full or partial)
    /// </summary>
    [HttpPost("{id:guid}/capture")]
    [ProducesResponseType(typeof(CaptureTransactionResponse), 200)]
    [ProducesResponseType(typeof(CaptureTransactionResponse), 400)]
    [ProducesResponseType(404)]
    public async Task<IActionResult> CaptureTransaction(Guid id, [FromBody] CaptureTransactionRequest request, CancellationToken ct)
    {
        var command = new Application.Features.Payments.Commands.CaptureTransaction.CaptureTransactionCommand(
            id,
            request.Amount?.Amount,
            request.Amount?.Currency,
            request.Reason,
            request.Metadata);

        var result = await _mediator.Send(command, ct);

        if (!result.IsSuccess)
        {
            return result.ErrorCategory == "NotFound" 
                ? NotFound(new { ErrorCode = result.ErrorCode, Message = result.Error }) 
                : BadRequest(new { ErrorCode = result.ErrorCode, Message = result.Error });
        }

        return Ok(result.Value);
    }
}

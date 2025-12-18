using Asp.Versioning;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Payment.Application.Features.Merchants.Commands.CreateMerchant;
using Payment.Application.Features.Merchants.Commands.CreateSubMerchant;
using Payment.Application.Features.Merchants.Commands.DeleteMerchant;
using Payment.Application.Features.Merchants.Commands.UpdateMerchant;
using Payment.Application.Features.Merchants.Queries.GetMerchantById;
using Payment.Application.Features.Merchants.Queries.GetMerchants;
using Payment.Application.Features.Merchants.Queries.GetMerchants;
using Payment.Application.Features.Merchants.Commands.UpdateSplitRules;
using Payment.Contract.V1.Merchants;

namespace Payment.Api.Controllers;

[ApiController]
[ApiVersion("1.0")]
[Route("v{version:apiVersion}/merchants")]
public class MerchantsController : ControllerBase
{
    private readonly IMediator _mediator;

    public MerchantsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateMerchantRequest request)
    {
        var command = new CreateMerchantCommand(request);
        var result = await _mediator.Send(command);

        if (!result.IsSuccess)
        {
            return BadRequest(result.Error);
        }

        return CreatedAtAction(nameof(GetById), new { id = result.Value.Id }, result.Value);
    }

    [HttpPost("{id}/sub-merchants")]
    public async Task<IActionResult> CreateSubMerchant(Guid id, [FromBody] CreateSubMerchantRequest request)
    {
        var command = new CreateSubMerchantCommand(id, request);
        var result = await _mediator.Send(command);

        if (!result.IsSuccess)
        {
            return BadRequest(result.Error);
        }

        return CreatedAtAction(nameof(GetById), new { id = result.Value.Id }, result.Value);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateMerchantRequest request)
    {
        
        if (id != request.Id)
        {
            return BadRequest("Id mismatch");
        }

        var command = new UpdateMerchantCommand(request);
        var result = await _mediator.Send(command);

        if (!result.IsSuccess)
        {
            return BadRequest(result.Error);
        }

        return Ok(result.Value);
    }

    [HttpPut("{id}/split-rules")]
    public async Task<IActionResult> UpdateSplitRules(Guid id, [FromBody] UpdateSplitRulesRequest request)
    {
        var command = new UpdateSplitRulesCommand(id, request);
        var result = await _mediator.Send(command);

        if (!result.IsSuccess)
        {
            return BadRequest(result.Error);
        }

        return Ok(result.Value);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var command = new DeleteMerchantCommand(id);
        var result = await _mediator.Send(command);

        if (!result.IsSuccess)
        {
            return BadRequest(result.Error);
        }

        return NoContent();
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var query = new GetMerchantByIdQuery(id);
        var result = await _mediator.Send(query);

        if (!result.IsSuccess)
        {
            return NotFound(result.Error);
        }

        return Ok(result.Value);
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var query = new GetMerchantsQuery();
        var result = await _mediator.Send(query);

        if (!result.IsSuccess)
        {
            return BadRequest(result.Error);
        }

        return Ok(result.Value);
    }
}
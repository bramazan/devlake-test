using Asp.Versioning;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Payment.Application.Features.Installments.Queries;
using Payment.Contract.V1.Installments;
using Payment.Domain.ValueObjects;

namespace Payment.Api.Controllers;

[ApiController]
[ApiVersion("1.0")]
[Route("v{version:apiVersion}/installments")]
public class InstallmentsController : ControllerBase
{
    private readonly ISender _sender;

    public InstallmentsController(ISender sender)
    {
        _sender = sender;
    }

    [HttpGet]
    [ProducesResponseType(typeof(InstallmentResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GetInstallments([FromQuery] string binNumber, [FromQuery] decimal price, [FromQuery] string? currency)
    {
        var query = new GetInstallmentsQuery(binNumber, new Money(price, currency ?? "TRY"));
        var result = await _sender.Send(query);

        if (result.IsSuccess)
        {
            return Ok(result.Value);
        }

        return BadRequest(result.Error);
    }
}
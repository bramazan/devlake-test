using MediatR;
using Microsoft.AspNetCore.Mvc;
using Payment.Application.Features.Installments.Queries;
using Payment.Contract.V1.Installments;

namespace Payment.Api.Controllers;

[ApiController]
[Route("api/v1/installments")]
public class InstallmentsController : ControllerBase
{
    private readonly ISender _sender;

    public InstallmentsController(ISender sender)
    {
        _sender = sender;
    }

    [HttpGet]
    public async Task<IActionResult> GetInstallments([FromQuery] string binNumber, [FromQuery] decimal price, [FromQuery] string currency = "TRY")
    {
        var query = new GetInstallmentsQuery(binNumber, price, currency);
        var result = await _sender.Send(query);

        if (result.IsSuccess)
        {
            return Ok(result.Value);
        }

        return NotFound(result.Error);
    }
}
using Asp.Versioning;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Payment.Application.Features.Bins.Queries;
using Payment.Contract.V1.Bins;

namespace Payment.Api.Controllers;

[ApiController]
[ApiVersion("1.0")]
[Route("v{version:apiVersion}/bins")]
public class BinsController : ControllerBase
{
    private readonly ISender _sender;

    public BinsController(ISender sender)
    {
        _sender = sender;
    }

    [HttpGet("{binNumber}")]
    [ProducesResponseType(typeof(BinResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetBin(string binNumber)
    {
        if (string.IsNullOrWhiteSpace(binNumber) || binNumber.Length < 6)
        {
            return BadRequest("Invalid BIN number.");
        }

        var query = new GetBinQuery(binNumber);
        var result = await _sender.Send(query);

        if (result.IsSuccess)
        {
            return Ok(result.Value);
        }

        return NotFound(result.Error);
    }
}
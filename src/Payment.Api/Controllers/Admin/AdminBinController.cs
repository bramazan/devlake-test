using MediatR;
using Microsoft.AspNetCore.Mvc;
using Payment.Application.Features.Bins.Commands.CreateBin;
using Payment.Application.Features.Bins.Commands.DeleteBin;
using Payment.Application.Features.Bins.Commands.UpdateBin;
using Payment.Contract.Common;

namespace Payment.Api.Controllers.Admin;

[ApiController]
[Route("api/v1/admin/bins")]
// [Authorize(Roles = "Admin")] // Uncomment when Auth is ready
public class AdminBinController : ControllerBase
{
    private readonly ISender _sender;

    public AdminBinController(ISender sender)
    {
        _sender = sender;
    }

    [HttpPost]
    public async Task<IActionResult> CreateBin([FromBody] CreateBinCommand command)
    {
        var result = await _sender.Send(command);
        if (result.IsSuccess)
        {
            return CreatedAtAction(nameof(CreateBin), new { id = result.Value }, result);
        }
        return BadRequest(result.Error);
    }

    [HttpPut("{binCode}")]
    public async Task<IActionResult> UpdateBin(string binCode, [FromBody] UpdateBinCommand command)
    {
        if (binCode != command.BinCode)
        {
            return BadRequest("Bin code mismatch.");
        }

        var result = await _sender.Send(command);
        if (result.IsSuccess)
        {
            return NoContent();
        }
        // Handle NotFound vs BadRequest? Using IsSuccess false usually implies Bad Request or Error, but we can check Error.Code
        if (result.ErrorCode == "Bin.NotFound")
             return NotFound(result.Error);

        return BadRequest(result.Error);
    }

    [HttpDelete("{binCode}")]
    public async Task<IActionResult> DeleteBin(string binCode)
    {
        var command = new DeleteBinCommand(binCode);
        var result = await _sender.Send(command);
        
        if (result.IsSuccess)
        {
            return NoContent();
        }

        if (result.ErrorCode == "Bin.NotFound")
             return NotFound(result.Error);

        return BadRequest(result.Error);
    }
}

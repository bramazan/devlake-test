using Microsoft.AspNetCore.Mvc;
using Payment.Application.Interfaces;
using Payment.Domain.Entities;
using Payment.Domain.Enums;

namespace Payment.Api.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
public class DisputesController : ControllerBase
{
    private readonly IDisputeService _disputeService;

    public DisputesController(IDisputeService disputeService)
    {
        _disputeService = disputeService;
    }

    [HttpGet]
    public async Task<IActionResult> GetDisputes([FromQuery] Guid merchantId, [FromQuery] int page = 1, [FromQuery] int pageSize = 20)
    {
        var disputes = await _disputeService.GetDisputesByMerchantIdAsync(merchantId, page, pageSize);
        return Ok(disputes);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetDispute(Guid id)
    {
        try
        {
            var dispute = await _disputeService.GetDisputeByIdAsync(id);
            return Ok(dispute);
        }
        catch (ArgumentException ex)
        {
            return NotFound(ex.Message);
        }
    }

    [HttpPost]
    public async Task<IActionResult> CreateDispute([FromBody] CreateDisputeRequest request)
    {
        try
        {
            var dispute = await _disputeService.CreateDisputeAsync(request.TransactionId, request.Reason, request.Amount, request.ReplyBy);
            return CreatedAtAction(nameof(GetDispute), new { id = dispute.Id }, dispute);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpPost("{id}/evidence")]
    public async Task<IActionResult> UploadEvidence(Guid id, IFormFile file)
    {
        if (file == null || file.Length == 0)
        {
            return BadRequest("File is empty");
        }

        try
        {
            using var stream = file.OpenReadStream();
            await _disputeService.UploadEvidenceAsync(id, stream, file.FileName, file.ContentType);
            return Ok();
        }
        catch (ArgumentException ex)
        {
            return NotFound(ex.Message);
        }
    }
}

public class CreateDisputeRequest
{
    public Guid TransactionId { get; set; }
    public string Reason { get; set; }
    public decimal Amount { get; set; }
    public DateTime? ReplyBy { get; set; }
}

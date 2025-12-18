using Microsoft.AspNetCore.Mvc;
using Asp.Versioning;
using Payment.Application.Interfaces;

namespace Payment.API.Controllers;

[ApiController]
[Route("api/v1/privacy")]
[ApiVersion("1.0")]
public class PrivacyController : ControllerBase
{
    private readonly IAnonymizationService _anonymizationService;
    private readonly IUserDataExportService _userDataExportService;
    private readonly ILogger<PrivacyController> _logger;

    public PrivacyController(
        IAnonymizationService anonymizationService, 
        IUserDataExportService userDataExportService,
        ILogger<PrivacyController> logger)
    {
        _anonymizationService = anonymizationService;
        _userDataExportService = userDataExportService;
        _logger = logger;
    }

    [HttpPost("merchants/{id:guid}/anonymize")]
    public async Task<IActionResult> AnonymizeMerchant(Guid id, CancellationToken cancellationToken)
    {
        _logger.LogInformation("Anonymization request received for MerchantId: {MerchantId}", id);
        
        // TODO: Add Authorization check here (Is Admin or Owner?)

        try
        {
            await _anonymizationService.AnonymizeMerchantAsync(id, cancellationToken);
            _logger.LogInformation("Merchant anonymized successfully. MerchantId: {MerchantId}", id);
            return Ok(new { message = "Merchant data anonymized successfully." });
        }
        catch (KeyNotFoundException ex)
        {
            _logger.LogWarning("Merchant not found for anonymization. Id: {MerchantId}", id);
            return NotFound(new { error = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred during merchant anonymization. MerchantId: {MerchantId}", id);
            return StatusCode(500, new { error = "Internal server error during anonymization." });
        }
    }

    [HttpPost("merchants/{id:guid}/export")]
    public async Task<IActionResult> ExportMerchantData(Guid id, CancellationToken cancellationToken)
    {
        _logger.LogInformation("Data export request received for MerchantId: {MerchantId}", id);

        // TODO: Add Authorization check here

        try
        {
            var data = await _userDataExportService.ExportMerchantDataAsync(id, cancellationToken);
            
            _logger.LogInformation("Merchant data exported successfully. MerchantId: {MerchantId}", id);
            
            return File(
                data, 
                "application/json", 
                $"merchant_export_{id}_{DateTime.UtcNow:yyyyMMdd}.json"
            );
        }
        catch (KeyNotFoundException ex)
        {
            _logger.LogWarning("Merchant not found for export. Id: {MerchantId}", id);
            return NotFound(new { error = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred during merchant data export. MerchantId: {MerchantId}", id);
            return StatusCode(500, new { error = "Internal server error during data export." });
        }
    }
}

using System.ComponentModel.DataAnnotations;
using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Payment.Domain.Interfaces;
using Payment.Domain.Models;

namespace Payment.Api.Controllers;

/// <summary>
/// API for ledger reconciliation operations.
/// </summary>
[ApiController]
[Route("api/v1/[controller]")]
[ApiVersion("1.0")]
public class ReconciliationController : ControllerBase
{
    private readonly IReconciliationService _reconciliationService;
    private readonly ILogger<ReconciliationController> _logger;

    public ReconciliationController(
        IReconciliationService reconciliationService,
        ILogger<ReconciliationController> logger)
    {
        _reconciliationService = reconciliationService;
        _logger = logger;
    }

    /// <summary>
    /// Runs an on-demand reconciliation for the specified date range.
    /// </summary>
    /// <param name="request">Reconciliation request parameters</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Reconciliation report with matches and discrepancies</returns>
    [HttpPost("run")]
    [ProducesResponseType(typeof(ReconciliationReportResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> RunReconciliation(
        [FromBody] ReconciliationRequest request,
        CancellationToken cancellationToken)
    {
        _logger.LogInformation(
            "Manual reconciliation requested for {StartDate} to {EndDate}, MerchantId: {MerchantId}",
            request.StartDate, request.EndDate, request.MerchantId?.ToString() ?? "ALL");

        var result = await _reconciliationService.RunReconciliationAsync(
            request.StartDate,
            request.EndDate,
            request.MerchantId,
            cancellationToken);

        if (!result.IsSuccess)
        {
            return Problem(
                title: "Reconciliation Failed",
                detail: result.ErrorMessage,
                statusCode: StatusCodes.Status500InternalServerError);
        }

        var report = result.Data!;
        var response = new ReconciliationReportResponse
        {
            Id = report.Id,
            StartDate = report.StartDate,
            EndDate = report.EndDate,
            ExecutedAt = report.ExecutedAt,
            Duration = report.Duration.ToString(@"hh\:mm\:ss"),
            Summary = new ReconciliationSummary
            {
                TotalDbTransactions = report.TotalDbTransactions,
                TotalLedgerTransactions = report.TotalLedgerTransactions,
                MatchedCount = report.MatchedCount,
                MismatchCount = report.MismatchCount,
                OrphanDbCount = report.OrphanDbCount,
                OrphanLedgerCount = report.OrphanLedgerCount,
                PendingSyncCount = report.PendingSyncCount,
                MatchRate = report.MatchRate
            },
            Discrepancies = report.Discrepancies.Select(d => new DiscrepancyResponse
            {
                TransactionId = d.TransactionId,
                LedgerTransactionId = d.LedgerTransactionId,
                Status = d.Status.ToString(),
                DbAmount = d.DbAmount,
                LedgerAmount = d.LedgerAmount,
                Difference = d.Difference,
                Notes = d.Notes
            }).ToList()
        };

        return Ok(response);
    }
}

/// <summary>
/// Request body for triggering reconciliation.
/// </summary>
public class ReconciliationRequest
{
    /// <summary>
    /// Start date for reconciliation (inclusive).
    /// </summary>
    [Required]
    public DateOnly StartDate { get; set; }

    /// <summary>
    /// End date for reconciliation (inclusive).
    /// </summary>
    [Required]
    public DateOnly EndDate { get; set; }

    /// <summary>
    /// Optional merchant filter.
    /// </summary>
    public Guid? MerchantId { get; set; }
}

/// <summary>
/// Response body for reconciliation results.
/// </summary>
public class ReconciliationReportResponse
{
    public Guid Id { get; set; }
    public DateOnly StartDate { get; set; }
    public DateOnly EndDate { get; set; }
    public DateTime ExecutedAt { get; set; }
    public string Duration { get; set; } = string.Empty;
    public ReconciliationSummary Summary { get; set; } = new();
    public List<DiscrepancyResponse> Discrepancies { get; set; } = new();
}

public class ReconciliationSummary
{
    public int TotalDbTransactions { get; set; }
    public int TotalLedgerTransactions { get; set; }
    public int MatchedCount { get; set; }
    public int MismatchCount { get; set; }
    public int OrphanDbCount { get; set; }
    public int OrphanLedgerCount { get; set; }
    public int PendingSyncCount { get; set; }
    public decimal MatchRate { get; set; }
}

public class DiscrepancyResponse
{
    public Guid? TransactionId { get; set; }
    public string? LedgerTransactionId { get; set; }
    public string Status { get; set; } = string.Empty;
    public decimal? DbAmount { get; set; }
    public decimal? LedgerAmount { get; set; }
    public decimal? Difference { get; set; }
    public string? Notes { get; set; }
}

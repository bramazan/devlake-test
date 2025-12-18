using Asp.Versioning;
using Microsoft.AspNetCore.Mvc;
using Payment.Domain.Entities;
using Payment.Domain.Interfaces;
using System.Text;
using System.Text.Json;

namespace Payment.Api.Controllers;

/// <summary>
/// API controller for settlement operations.
/// </summary>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/settlements")]
public class SettlementController : ControllerBase
{
    private readonly ISettlementService _settlementService;
    private readonly ILogger<SettlementController> _logger;

    public SettlementController(
        ISettlementService settlementService,
        ILogger<SettlementController> logger)
    {
        _settlementService = settlementService;
        _logger = logger;
    }

    /// <summary>
    /// Triggers on-demand settlement calculation for a date range.
    /// </summary>
    [HttpPost("calculate")]
    [ProducesResponseType(typeof(List<SettlementResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Calculate(
        [FromBody] CalculateSettlementRequest request,
        CancellationToken cancellationToken)
    {
        _logger.LogInformation(
            "Settlement calculation requested for {StartDate} to {EndDate}, MerchantId: {MerchantId}",
            request.StartDate, request.EndDate, request.MerchantId);

        if (request.EndDate < request.StartDate)
        {
            return BadRequest(new ProblemDetails
            {
                Title = "Invalid date range",
                Detail = "End date must be greater than or equal to start date"
            });
        }

        var result = await _settlementService.CalculateSettlementsAsync(
            request.StartDate,
            request.EndDate,
            request.MerchantId,
            cancellationToken);

        if (!result.IsSuccess)
        {
            return BadRequest(new ProblemDetails
            {
                Title = "Settlement calculation failed",
                Detail = result.ErrorMessage
            });
        }

        var settlements = result.Data!.Select(MapToResponse).ToList();
        return Ok(settlements);
    }

    /// <summary>
    /// Gets a settlement by ID with its items.
    /// </summary>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(SettlementDetailResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
    {
        var result = await _settlementService.GetSettlementAsync(id, cancellationToken);

        if (!result.IsSuccess)
        {
            return NotFound(new ProblemDetails
            {
                Title = "Settlement not found",
                Detail = result.ErrorMessage
            });
        }

        return Ok(MapToDetailResponse(result.Data!));
    }

    /// <summary>
    /// Gets settlements for a merchant with optional date filtering.
    /// </summary>
    [HttpGet("merchant/{merchantId:guid}")]
    [ProducesResponseType(typeof(List<SettlementResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetByMerchant(
        Guid merchantId,
        [FromQuery] DateOnly? startDate,
        [FromQuery] DateOnly? endDate,
        CancellationToken cancellationToken)
    {
        var result = await _settlementService.GetSettlementsByMerchantAsync(
            merchantId,
            startDate,
            endDate,
            cancellationToken);

        var settlements = result.Data!.Select(MapToResponse).ToList();
        return Ok(settlements);
    }

    /// <summary>
    /// Exports a settlement in JSON or CSV format.
    /// </summary>
    [HttpGet("{id:guid}/export")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Export(
        Guid id,
        [FromQuery] string format = "json",
        CancellationToken cancellationToken = default)
    {
        var result = await _settlementService.GetSettlementAsync(id, cancellationToken);

        if (!result.IsSuccess)
        {
            return NotFound(new ProblemDetails
            {
                Title = "Settlement not found",
                Detail = result.ErrorMessage
            });
        }

        var settlement = result.Data!;

        return format.ToLowerInvariant() switch
        {
            "json" => ExportAsJson(settlement),
            "csv" => ExportAsCsv(settlement),
            _ => BadRequest(new ProblemDetails
            {
                Title = "Invalid export format",
                Detail = "Supported formats: json, csv"
            })
        };
    }

    private IActionResult ExportAsJson(Settlement settlement)
    {
        var export = new
        {
            Settlement = MapToDetailResponse(settlement),
            ExportedAt = DateTime.UtcNow
        };

        var json = JsonSerializer.Serialize(export, new JsonSerializerOptions
        {
            WriteIndented = true,
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        });

        return File(
            Encoding.UTF8.GetBytes(json),
            "application/json",
            $"settlement_{settlement.Id}_{settlement.PeriodStart:yyyyMMdd}_{settlement.PeriodEnd:yyyyMMdd}.json");
    }

    private IActionResult ExportAsCsv(Settlement settlement)
    {
        var csv = new StringBuilder();
        
        // Header
        csv.AppendLine("TransactionId,TransactionDate,ItemType,GrossAmount,CommissionRate,CommissionAmount,FixedFee,NetAmount");
        
        // Data rows
        foreach (var item in settlement.Items)
        {
            csv.AppendLine(
                $"{item.TransactionId},{item.TransactionDate:yyyy-MM-dd},{item.ItemType}," +
                $"{item.GrossAmount:F4},{item.CommissionRate:F4},{item.CommissionAmount:F4}," +
                $"{item.FixedFee:F4},{item.NetAmount:F4}");
        }
        
        // Summary row
        csv.AppendLine();
        csv.AppendLine("SUMMARY");
        csv.AppendLine($"Total Transactions,{settlement.TotalTransactions}");
        csv.AppendLine($"Total Refunds,{settlement.TotalRefunds}");
        csv.AppendLine($"Gross Amount,{settlement.GrossAmount:F4}");
        csv.AppendLine($"Total Commission,{settlement.TotalCommission:F4}");
        csv.AppendLine($"Total Fixed Fees,{settlement.TotalFixedFees:F4}");
        csv.AppendLine($"Net Amount,{settlement.NetAmount:F4}");

        return File(
            Encoding.UTF8.GetBytes(csv.ToString()),
            "text/csv",
            $"settlement_{settlement.Id}_{settlement.PeriodStart:yyyyMMdd}_{settlement.PeriodEnd:yyyyMMdd}.csv");
    }

    private static SettlementResponse MapToResponse(Settlement settlement)
    {
        return new SettlementResponse(
            settlement.Id,
            settlement.MerchantId,
            settlement.Merchant?.Name ?? "Unknown",
            settlement.PeriodStart,
            settlement.PeriodEnd,
            settlement.SettlementDate,
            settlement.TotalTransactions,
            settlement.TotalRefunds,
            settlement.GrossAmount,
            settlement.TotalCommission,
            settlement.TotalFixedFees,
            settlement.NetAmount,
            settlement.Currency,
            settlement.Status.ToString(),
            settlement.CalculatedAt);
    }

    private static SettlementDetailResponse MapToDetailResponse(Settlement settlement)
    {
        return new SettlementDetailResponse(
            settlement.Id,
            settlement.MerchantId,
            settlement.Merchant?.Name ?? "Unknown",
            settlement.PeriodStart,
            settlement.PeriodEnd,
            settlement.SettlementDate,
            settlement.TotalTransactions,
            settlement.TotalRefunds,
            settlement.GrossAmount,
            settlement.TotalCommission,
            settlement.TotalFixedFees,
            settlement.NetAmount,
            settlement.Currency,
            settlement.Status.ToString(),
            settlement.CalculatedAt,
            settlement.Items.Select(i => new SettlementItemResponse(
                i.Id,
                i.TransactionId,
                i.TransactionDate,
                i.ItemType.ToString(),
                i.GrossAmount,
                i.CommissionRate,
                i.CommissionAmount,
                i.FixedFee,
                i.NetAmount
            )).ToList());
    }
}

// DTOs
public record CalculateSettlementRequest(
    DateOnly StartDate,
    DateOnly EndDate,
    Guid? MerchantId = null);

public record SettlementResponse(
    Guid Id,
    Guid MerchantId,
    string MerchantName,
    DateOnly PeriodStart,
    DateOnly PeriodEnd,
    DateOnly SettlementDate,
    int TotalTransactions,
    int TotalRefunds,
    decimal GrossAmount,
    decimal TotalCommission,
    decimal TotalFixedFees,
    decimal NetAmount,
    string Currency,
    string Status,
    DateTime CalculatedAt);

public record SettlementDetailResponse(
    Guid Id,
    Guid MerchantId,
    string MerchantName,
    DateOnly PeriodStart,
    DateOnly PeriodEnd,
    DateOnly SettlementDate,
    int TotalTransactions,
    int TotalRefunds,
    decimal GrossAmount,
    decimal TotalCommission,
    decimal TotalFixedFees,
    decimal NetAmount,
    string Currency,
    string Status,
    DateTime CalculatedAt,
    List<SettlementItemResponse> Items);

public record SettlementItemResponse(
    Guid Id,
    Guid TransactionId,
    DateOnly TransactionDate,
    string ItemType,
    decimal GrossAmount,
    decimal CommissionRate,
    decimal CommissionAmount,
    decimal FixedFee,
    decimal NetAmount);

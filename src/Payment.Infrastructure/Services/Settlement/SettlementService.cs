using System.Diagnostics;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Payment.Application.Interfaces;
using Payment.Domain.Common;
using Payment.Domain.Entities;
using Payment.Domain.Enums;
using Payment.Domain.Interfaces;

namespace Payment.Infrastructure.Services.Settlement;

/// <summary>
/// Service for calculating merchant settlements.
/// Aggregates completed transactions and refunds, applies commission rates,
/// and calculates net payouts with valour date adjustments.
/// </summary>
public class SettlementService : ISettlementService
{
    private readonly IAppDbContext _dbContext;
    private readonly IValourService _valourService;
    private readonly SettlementOptions _options;
    private readonly ILogger<SettlementService> _logger;

    public SettlementService(
        IAppDbContext dbContext,
        IValourService valourService,
        IOptions<SettlementOptions> options,
        ILogger<SettlementService> logger)
    {
        _dbContext = dbContext;
        _valourService = valourService;
        _options = options.Value;
        _logger = logger;
    }

    public async Task<Result<List<Domain.Entities.Settlement>>> CalculateSettlementsAsync(
        DateOnly startDate,
        DateOnly endDate,
        Guid? merchantId = null,
        CancellationToken cancellationToken = default)
    {
        var stopwatch = Stopwatch.StartNew();
        
        _logger.LogInformation(
            "Starting settlement calculation for {StartDate} to {EndDate}, MerchantId: {MerchantId}",
            startDate, endDate, merchantId?.ToString() ?? "ALL");

        try
        {
            // Get completed transactions for the period
            var startDateTime = startDate.ToDateTime(TimeOnly.MinValue);
            var endDateTime = endDate.ToDateTime(TimeOnly.MaxValue);

            var transactionsQuery = _dbContext.Transactions
                .AsNoTracking()
                .Where(t => t.CreatedAt >= startDateTime && t.CreatedAt <= endDateTime)
                .Where(t => t.Status == TransactionStatus.Completed || 
                           t.Status == TransactionStatus.PartiallyRefunded ||
                           t.Status == TransactionStatus.Refunded);

            if (merchantId.HasValue)
            {
                transactionsQuery = transactionsQuery.Where(t => t.MerchantId == merchantId.Value);
            }

            var transactions = await transactionsQuery
                .Include(t => t.Refunds.Where(r => r.Status == RefundStatus.Completed))
                .ToListAsync(cancellationToken);

            _logger.LogInformation("Found {Count} transactions for settlement", transactions.Count);

            if (transactions.Count == 0)
            {
                _logger.LogInformation("No transactions to settle for the period");
                return Result<List<Domain.Entities.Settlement>>.Success(new List<Domain.Entities.Settlement>());
            }

            // Group by merchant and currency
            var groupedTransactions = transactions
                .GroupBy(t => new { t.MerchantId, t.Currency })
                .ToList();

            var settlements = new List<Domain.Entities.Settlement>();

            foreach (var group in groupedTransactions)
            {
                var settlement = await CreateSettlementForMerchantAsync(
                    group.Key.MerchantId,
                    group.Key.Currency,
                    startDate,
                    endDate,
                    group.ToList(),
                    cancellationToken);

                if (settlement != null)
                {
                    settlements.Add(settlement);
                }
            }

            // Save settlements to database
            foreach (var settlement in settlements)
            {
                _dbContext.Settlements.Add(settlement);
            }

            await _dbContext.SaveChangesAsync(cancellationToken);

            stopwatch.Stop();
            _logger.LogInformation(
                "Settlement calculation completed in {Duration}. Created {Count} settlements",
                stopwatch.Elapsed, settlements.Count);

            return Result<List<Domain.Entities.Settlement>>.Success(settlements);
        }
        catch (Exception ex)
        {
            stopwatch.Stop();
            _logger.LogError(ex, "Settlement calculation failed after {Duration}", stopwatch.Elapsed);
            return Result<List<Domain.Entities.Settlement>>.Failure("SYSTEM_ERROR", $"Settlement calculation failed: {ex.Message}");
        }
    }

    public async Task<Result<Domain.Entities.Settlement>> GetSettlementAsync(
        Guid settlementId,
        CancellationToken cancellationToken = default)
    {
        var settlement = await _dbContext.Settlements
            .Include(s => s.Items)
            .Include(s => s.Merchant)
            .FirstOrDefaultAsync(s => s.Id == settlementId, cancellationToken);

        if (settlement == null)
        {
            return Result<Domain.Entities.Settlement>.Failure("NOT_FOUND", $"Settlement {settlementId} not found");
        }

        return Result<Domain.Entities.Settlement>.Success(settlement);
    }

    public async Task<Result<List<Domain.Entities.Settlement>>> GetSettlementsByMerchantAsync(
        Guid merchantId,
        DateOnly? startDate = null,
        DateOnly? endDate = null,
        CancellationToken cancellationToken = default)
    {
        var query = _dbContext.Settlements
            .AsNoTracking()
            .Include(s => s.Merchant)
            .Where(s => s.MerchantId == merchantId);

        if (startDate.HasValue)
        {
            query = query.Where(s => s.PeriodEnd >= startDate.Value);
        }

        if (endDate.HasValue)
        {
            query = query.Where(s => s.PeriodStart <= endDate.Value);
        }

        var settlements = await query
            .OrderByDescending(s => s.PeriodStart)
            .ToListAsync(cancellationToken);

        return Result<List<Domain.Entities.Settlement>>.Success(settlements);
    }

    private async Task<Domain.Entities.Settlement?> CreateSettlementForMerchantAsync(
        Guid merchantId,
        string currency,
        DateOnly periodStart,
        DateOnly periodEnd,
        List<Transaction> transactions,
        CancellationToken cancellationToken)
    {
        // Check if settlement already exists for this period
        var existingSettlement = await _dbContext.Settlements
            .FirstOrDefaultAsync(s => 
                s.MerchantId == merchantId && 
                s.PeriodStart == periodStart && 
                s.PeriodEnd == periodEnd &&
                s.Currency == currency, 
                cancellationToken);

        if (existingSettlement != null)
        {
            _logger.LogWarning(
                "Settlement already exists for merchant {MerchantId}, period {Start}-{End}. Skipping.",
                merchantId, periodStart, periodEnd);
            return null;
        }

        // Get merchant's commission rate (simplified - could be card-type specific)
        var commissionRate = await GetMerchantCommissionRateAsync(merchantId, currency, cancellationToken);
        var fixedFee = 0m; // Could be retrieved from configuration

        // Calculate settlement date using valour service
        var settlementDate = _valourService.CalculateSettlementDate(periodEnd, merchantId);

        var settlement = new Domain.Entities.Settlement(
            merchantId,
            periodStart,
            periodEnd,
            settlementDate,
            currency);

        // Add sale transactions
        foreach (var tx in transactions)
        {
            var transactionDate = DateOnly.FromDateTime(tx.CreatedAt);
            var saleItem = SettlementItem.CreateSale(
                settlement.Id,
                tx.Id,
                transactionDate,
                tx.PaidAmount,
                commissionRate,
                fixedFee);

            settlement.AddItem(saleItem);

            // Add refunds as separate items
            foreach (var refund in tx.Refunds.Where(r => r.Status == RefundStatus.Completed))
            {
                var refundDate = DateOnly.FromDateTime(refund.CreatedAt);
                var refundItem = SettlementItem.CreateRefund(
                    settlement.Id,
                    tx.Id, // Link to original transaction
                    refundDate,
                    refund.Amount,
                    commissionRate,
                    returnCommission: true);

                settlement.AddItem(refundItem);
            }
        }

        settlement.MarkAsCalculated();

        _logger.LogInformation(
            "Created settlement for merchant {MerchantId}: Gross={Gross}, Commission={Commission}, Net={Net}",
            merchantId, settlement.GrossAmount, settlement.TotalCommission, settlement.NetAmount);

        return settlement;
    }

    private async Task<decimal> GetMerchantCommissionRateAsync(Guid merchantId, string currency, CancellationToken cancellationToken)
    {
        // Try to get merchant-specific rate for the specific currency
        var merchantRate = await _dbContext.CommissionRates
            .Where(r => r.MerchantId == merchantId && r.Currency == currency && r.IsActive)
            .OrderByDescending(r => r.CreatedAt)
            .FirstOrDefaultAsync(cancellationToken);

        if (merchantRate != null)
        {
            return merchantRate.Rate;
        }

        // Return default rate (could be from configuration)
        return 2.5m; // Default 2.5% commission
    }
}

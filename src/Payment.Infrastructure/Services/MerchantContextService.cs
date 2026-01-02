using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Payment.Application.Interfaces;
using Payment.Contract.Common;
using Payment.Domain.Entities;

namespace Payment.Infrastructure.Services;

/// <summary>
/// Centralized service for merchant validation and retrieval.
/// Ensures merchant is fetched once per request and validated consistently.
/// </summary>
public class MerchantContextService : IMerchantContextService
{
    private readonly IAppDbContext _dbContext;
    private readonly ILogger<MerchantContextService> _logger;

    public MerchantContextService(
        IAppDbContext dbContext,
        ILogger<MerchantContextService> logger)
    {
        _dbContext = dbContext;
        _logger = logger;
    }

    public async Task<Result<Merchant>> GetAndValidateMerchantAsync(string merchantId, CancellationToken ct = default)
    {
        // 1. Validate format
        if (!Guid.TryParse(merchantId, out var merchantGuid))
        {
            _logger.LogWarning("Invalid MerchantId format: {MerchantId}", merchantId);
            return Result<Merchant>.Failure(
                ErrorCodes.InvalidRequest,
                "Invalid MerchantId format",
                ErrorCategories.Validation);
        }

        // 2. Fetch merchant from database
        var merchant = await _dbContext.Merchants
            .FirstOrDefaultAsync(m => m.Id == merchantGuid, ct);

        // 3. Validate existence
        if (merchant == null)
        {
            _logger.LogWarning("Merchant not found: {MerchantId}", merchantId);
            return Result<Merchant>.Failure(
                ErrorCodes.MerchantNotFound,
                "Merchant not found",
                ErrorCategories.Validation);
        }

        // 4. Validate active status
        if (!merchant.IsActive)
        {
            _logger.LogWarning("Merchant is inactive: {MerchantId}", merchantId);
            return Result<Merchant>.Failure(
                ErrorCodes.MerchantNotFound,
                "Merchant is inactive",
                ErrorCategories.Validation);
        }

        _logger.LogDebug("Merchant validated successfully: {MerchantId}, Name: {MerchantName}",
            merchantId, merchant.Name);

        return Result<Merchant>.Success(merchant);
    }
}

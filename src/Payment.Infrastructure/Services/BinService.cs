using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Distributed;
using Payment.Application.Interfaces;
using Payment.Contract.Common;
using Payment.Domain.Common;
using Payment.Infrastructure.Persistence;
using System.Text.Json;

namespace Payment.Infrastructure.Services;

public class BinService : IBinService
{
    private readonly ApplicationDbContext _context;
    private readonly IDistributedCache _cache;

    public BinService(ApplicationDbContext context, IDistributedCache cache)
    {
        _context = context;
        _cache = cache;
    }

    public async Task<Result<BinDto>> GetBinInfoAsync(string binCode, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(binCode) || (binCode.Length != 6 && binCode.Length != 8))
        {
            return Result<BinDto>.Failure("Bin code must be 6 or 8 digits.", "Bin.InvalidLength", "Validation");
        }

        // 1. Try Cache
        string cacheKey = $"bin:{binCode}";
        var cachedData = await _cache.GetStringAsync(cacheKey, cancellationToken);
        if (!string.IsNullOrEmpty(cachedData))
        {
            var cachedBin = JsonSerializer.Deserialize<BinDto>(cachedData);
            if (cachedBin != null)
            {
                return Result<BinDto>.Success(cachedBin);
            }
        }

        // 2. Try DB
        var bin = await _context.Bins
            .AsNoTracking()
            .FirstOrDefaultAsync(b => b.BinCode == binCode, cancellationToken);

        if (bin == null)
        {
             if (binCode.Length == 8)
             {
                 var bin6 = binCode.Substring(0, 6);
                 bin = await _context.Bins
                    .AsNoTracking()
                    .FirstOrDefaultAsync(b => b.BinCode == bin6, cancellationToken);
             }
        }

        if (bin == null)
        {
            return Result<BinDto>.Failure($"Bin info not found for {binCode}", "Bin.NotFound", "NotFound");
        }

        // Fetch Bank Name
        var bankName = await _context.Banks
            .Where(b => b.Code == bin.BankCode)
            .Select(b => b.Name)
            .FirstOrDefaultAsync(cancellationToken) ?? string.Empty;

        var binDto = new BinDto
        {
            BinCode = bin.BinCode,
            BankCode = bin.BankCode,
            BankName = bankName,
            CardBrand = bin.CardBrand,
            CardType = bin.CardType,
            IsCommercial = bin.IsCommercial,
            IsTurkish = bin.IsTurkish
        };

        // 3. Set Cache (24h)
        var cacheOptions = new DistributedCacheEntryOptions
        {
            AbsoluteExpirationRelativeToNow = TimeSpan.FromHours(24)
        };
        await _cache.SetStringAsync(cacheKey, JsonSerializer.Serialize(binDto), cacheOptions, cancellationToken);

        return Result<BinDto>.Success(binDto);
    }
}
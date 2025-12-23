using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Distributed;
using Payment.Application.Interfaces;
using Payment.Contract.Common;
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

        // 2. Parse BIN to int for range query
        if (!int.TryParse(binCode, out int binNumber))
        {
            return Result<BinDto>.Failure($"Invalid BIN format: {binCode}", "Bin.InvalidFormat", "Validation");
        }

        // 3. Match
        var bin = await _context.BinCodes
            .AsNoTracking()
            .FirstOrDefaultAsync(b => binNumber >= b.BinMin && binNumber <= b.BinMax, cancellationToken);

        // 4. If not found and input is 8-digit, try 6-digit prefix
        if (bin == null && binCode.Length == 8)
        {
            var bin6Str = binCode.Substring(0, 6);
            if (int.TryParse(bin6Str, out int bin6Number))
            {
                bin = await _context.BinCodes
                   .AsNoTracking()
                   .FirstOrDefaultAsync(b => bin6Number >= b.BinMin && bin6Number <= b.BinMax, cancellationToken);
            }
        }

        if (bin == null)
        {
            return Result<BinDto>.Failure($"Bin info not found for {binCode}", "Bin.NotFound", "NotFound");
        }

        // Fetch Bank Name
        var bankName = bin.BankName;
        if (string.IsNullOrEmpty(bankName) && !string.IsNullOrEmpty(bin.BankCode))
        {
            bankName = await _context.Banks
                .AsNoTracking()
                .Where(b => b.Code == bin.BankCode)
                .Select(b => b.Name)
                .FirstOrDefaultAsync(cancellationToken) ?? string.Empty;
        }

        var binDto = new BinDto
        {
            BinCode = binCode,
            BankCode = bin.BankCode ?? string.Empty,
            BankName = bankName ?? string.Empty,
            CardBrand = bin.CardBrand?.ToString() ?? "Other",
            CardType = bin.CardType?.ToString() ?? "Credit",
            IsCommercial = bin.IsCommercial
        };

        // 5. Set Cache (24h)
        var cacheOptions = new DistributedCacheEntryOptions
        {
            AbsoluteExpirationRelativeToNow = TimeSpan.FromHours(24)
        };
        await _cache.SetStringAsync(cacheKey, JsonSerializer.Serialize(binDto), cacheOptions, cancellationToken);

        return Result<BinDto>.Success(binDto);
    }
}
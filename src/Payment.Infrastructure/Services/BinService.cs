using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Logging;
using Payment.Application.Interfaces;
using Payment.Contract.Common;
using Payment.Infrastructure.Persistence;
using System.Text.Json;

namespace Payment.Infrastructure.Services;

public class BinService : IBinService
{
    private readonly ApplicationDbContext _context;
    private readonly IDistributedCache _cache;
    private readonly ILogger<BinService> _logger;

    public BinService(ApplicationDbContext context, IDistributedCache cache, ILogger<BinService> logger)
    {
        _context = context;
        _cache = cache;
        _logger = logger;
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
            _logger.LogWarning("BIN parse hatası: {BinCode}", binCode);
            return Result<BinDto>.Failure($"Invalid BIN format: {binCode}", "Bin.InvalidFormat", "Validation");
        }

        // 6 haneli BIN için 00 padding uygula
        int searchNumber = binCode.Length == 6 ? binNumber * 100 : binNumber;
        _logger.LogInformation("BIN sorgusu başlıyor - binCode: '{BinCode}' (uzunluk: {Length}), orijinal: {BinNumber}, aranacak: {SearchNumber}", binCode, binCode.Length, binNumber, searchNumber);

        // 3. Match (padded ile)
        var bin = await _context.BinCodes
            .AsNoTracking()
            .FirstOrDefaultAsync(b => searchNumber >= b.BinMin && searchNumber <= b.BinMax, cancellationToken);

        if (bin == null)
        {
            _logger.LogWarning("Direkt BIN sorgusu başarısız - searchNumber: {SearchNumber}, örnek aralık: 51015200-51015299", searchNumber);
        }

        // 4. If not found and input is 8-digit, try 6-digit prefix
        if (bin == null && binCode.Length == 8)
        {
            var bin6Str = binCode.Substring(0, 6);
            if (int.TryParse(bin6Str, out int bin6Number))
            {
                int fallbackSearchNumber = bin6Number * 100;
                _logger.LogInformation("8 haneli fallback - padded 6 prefix: {FallbackSearchNumber}", fallbackSearchNumber);
                bin = await _context.BinCodes
                   .AsNoTracking()
                   .FirstOrDefaultAsync(b => fallbackSearchNumber >= b.BinMin && fallbackSearchNumber <= b.BinMax, cancellationToken);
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
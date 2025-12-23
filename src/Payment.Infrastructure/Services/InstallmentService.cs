using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Distributed;
using Payment.Domain.Entities;
using Payment.Domain.Enums;
using Payment.Domain.Interfaces;
using Payment.Domain.ValueObjects;
using Payment.Infrastructure.Persistence;
using System.Text.Json;

namespace Payment.Infrastructure.Services;

public class InstallmentService : IInstallmentService
{
    private readonly ApplicationDbContext _context;
    private readonly IDistributedCache _cache;

    public InstallmentService(ApplicationDbContext context, IDistributedCache cache)
    {
        _context = context;
        _cache = cache;
    }

    public async Task<InstallmentQueryResult?> GetInstallmentsAsync(string binNumber, Money price, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(binNumber) || binNumber.Length < 6)
            return null;

        if (!int.TryParse(binNumber.Substring(0, 6), out int binPrefixInt))
            return null;

        var cacheKey = $"installments:info:{binPrefixInt}";

        InstallmentCacheModel? cacheModel = null;

        // 1. Cache Check
        var cached = await _cache.GetStringAsync(cacheKey, cancellationToken);
        if (!string.IsNullOrEmpty(cached))
        {
            cacheModel = JsonSerializer.Deserialize<InstallmentCacheModel>(cached);
        }

        // 2. DB Query (if not in cache)
        if (cacheModel == null)
        {
            var installmentInfo = await _context.InstallmentInfos
                .Include(i => i.Connector)
                .ThenInclude(c => c.Bank)
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.BinPrefix == binPrefixInt && x.IsActive, cancellationToken);

            if (installmentInfo == null)
                return null;

            var options = JsonSerializer.Deserialize<List<InstallmentOptionDto>>(installmentInfo.Options) ?? new();

            // Map to CacheModel
            cacheModel = new InstallmentCacheModel
            {
                BinPrefix = installmentInfo.BinPrefix.ToString(),
                BankCode = installmentInfo.Connector.Bank.Code,
                BankName = installmentInfo.Connector.Bank.Name,
                CardType = CardType.Credit, 
                CardAssociation = CardAssociation.Visa,
                Force3ds = true,
                IsCommercial = installmentInfo.IsCommercial,
                Options = options
            };

            // Set Cache (24 hours)
            var cacheOptions = new DistributedCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = TimeSpan.FromHours(24)
            };
            await _cache.SetStringAsync(cacheKey, JsonSerializer.Serialize(cacheModel), cacheOptions, cancellationToken);
        }

        if (cacheModel == null) return null;

        // 3. Calculation
        var optionsResult = new List<InstallmentOptionResult>();
        
        foreach (var opt in cacheModel.Options.OrderBy(o => o.InstallmentNumber))
        {
            // Replicating Logic from InstallmentOption.Calculate
            // We can't use the Entity method directly on DTO.
            
            decimal rateMultiplier = 1 + (opt.CommissionRate / 100m);
            decimal totalAmount = price.Amount * rateMultiplier;
            decimal installmentAmount = totalAmount / opt.InstallmentNumber;

            // Rounding
            totalAmount = Math.Round(totalAmount, 2);
            installmentAmount = Math.Round(installmentAmount, 2);

            optionsResult.Add(new InstallmentOptionResult
            {
                InstallmentNumber = opt.InstallmentNumber,
                InstallmentPrice = new Money(installmentAmount, price.Currency),
                TotalPrice = new Money(totalAmount, price.Currency)
            });
        }

        var result = new InstallmentQueryResult
        {
            BinNumber = binNumber,
            Price = price,
            CardType = cacheModel.CardType,
            CardAssociation = cacheModel.CardAssociation,
            BankCode = cacheModel.BankCode,
            BankName = cacheModel.BankName,
            Force3ds = cacheModel.Force3ds,
            IsCommercial = cacheModel.IsCommercial,
            InstallmentOptions = optionsResult
        };

        return result;
    }

    private class InstallmentCacheModel
    {
        public string BinPrefix { get; set; } = string.Empty;
        public string BankCode { get; set; } = string.Empty;
        public string BankName { get; set; } = string.Empty;
        public Payment.Domain.Enums.CardType CardType { get; set; }
        public Payment.Domain.Enums.CardAssociation CardAssociation { get; set; }
        public bool Force3ds { get; set; }
        public bool IsCommercial { get; set; }
        public List<InstallmentOptionDto> Options { get; set; } = new();
    }

    private class InstallmentOptionDto
    {
        public int InstallmentNumber { get; set; }
        public decimal InterestRate { get; set; }
        public decimal CommissionRate { get; set; }
    }
}
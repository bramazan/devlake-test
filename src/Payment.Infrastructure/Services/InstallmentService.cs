using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Distributed;
using Payment.Domain.Entities;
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

        var binPrefix = binNumber.Substring(0, 6);
        var cacheKey = $"installments:{binPrefix}:{price.Currency}";

        // 1. Cache Check
        var cached = await _cache.GetStringAsync(cacheKey, cancellationToken);
        if (!string.IsNullOrEmpty(cached))
        {
             // We need to re-calculate amounts based on price?
             // Or cache the definition and calculate now?
             // If we cache "InstallmentInfo", we can calculate.
             // If we cache "QueryResult" for this price, it's inefficient (price varies).
             // Strategy: Cache InstallmentInfo (definition).
             // But existing interface returns QueryResult (which includes calculated amounts).
             // So I should Cache the EF Entity (InstallmentInfo) or similar DTO.
             
             // Let's first try DB directly for simplicity, or cache only the Info.
        }

        // 2. DB Query
        var installmentInfo = await _context.InstallmentInfos
            .Include(i => i.InstallmentOptions)
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.BinPrefix == binPrefix && x.IsActive, cancellationToken);

        if (installmentInfo == null)
            return null;

        // 3. Calculation
        var optionsResult = new List<InstallmentOptionResult>();
        
        // Always add Single Shot (1 taksit) if not present? 
        // Or strictly follow options.
        // Usually 1 installment is always valid (Commission 0).
        // Let's assume options list covers it, or default.
        
        foreach (var opt in installmentInfo.InstallmentOptions.OrderBy(o => o.InstallmentNumber))
        {
            var calculated = opt.Calculate(price);
            optionsResult.Add(new InstallmentOptionResult
            {
                InstallmentNumber = opt.InstallmentNumber,
                InstallmentPrice = calculated.InstallmentAmount,
                TotalPrice = calculated.TotalAmount
            });
        }

        var result = new InstallmentQueryResult
        {
            BinNumber = binNumber,
            Price = price,
            CardType = installmentInfo.CardType,
            CardAssociation = installmentInfo.CardAssociation,
            // CardBrand in Info not present? "CardAssociation" maps to it.
            BankCode = installmentInfo.BankCode,
            BankName = installmentInfo.BankName,
            Force3ds = installmentInfo.Force3ds,
            IsCommercial = installmentInfo.IsCommercial,
            InstallmentOptions = optionsResult
        };

        return result;
    }
}
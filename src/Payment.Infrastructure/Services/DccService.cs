using Payment.Application.Interfaces;
using Payment.Contract.Common;
using Payment.Domain.ValueObjects;
using Microsoft.Extensions.Logging;

namespace Payment.Infrastructure.Services;

/// <summary>
/// Implementation of IDccService for Dynamic Currency Conversion operations.
/// </summary>
public class DccService : IDccService
{
    private readonly IExchangeRateService _exchangeRateService;
    private readonly IAppDbContext _context;
    private readonly ILogger<DccService> _logger;

    // Visa/Mastercard DCC guidelines: max spread 6%
    private const decimal MaxSpreadRate = 0.06m;
    private const decimal MinSpreadRate = 0.02m;
    
    // DCC offer validity period (5 minutes)
    private static readonly TimeSpan OfferValidityPeriod = TimeSpan.FromMinutes(5);

    public DccService(
        IExchangeRateService exchangeRateService,
        IAppDbContext context,
        ILogger<DccService> logger)
    {
        _exchangeRateService = exchangeRateService;
        _context = context;
        _logger = logger;
    }

    public async Task<Result<DccOffer>> CalculateDccOfferAsync(
        decimal merchantAmount,
        string merchantCurrency,
        string cardholderCurrency,
        Guid merchantId,
        CancellationToken ct = default)
    {
        _logger.LogInformation(
            "Calculating DCC offer: MerchantAmount={MerchantAmount}, MerchantCurrency={MerchantCurrency}, CardholderCurrency={CardholderCurrency}, MerchantId={MerchantId}",
            merchantAmount, merchantCurrency, cardholderCurrency, merchantId);

        if (merchantCurrency == cardholderCurrency)
        {
            _logger.LogWarning("DCC not applicable: same currency ({Currency})", merchantCurrency);
            return Result<DccOffer>.Failure(
                "DCC is not applicable when merchant and cardholder currencies are the same",
                "DCC_SAME_CURRENCY",
                "Validation");
        }

        // Get merchant configuration
        var merchant = await _context.Merchants.FindAsync(new object[] { merchantId }, ct);
        if (merchant == null)
        {
            _logger.LogWarning("Merchant not found: {MerchantId}", merchantId);
            return Result<DccOffer>.Failure("Merchant not found", "Merchant.NotFound", "NotFound");
        }

        if (!merchant.DccEnabled)
        {
            _logger.LogInformation("DCC not enabled for merchant: {MerchantId}", merchantId);
            return Result<DccOffer>.Failure(
                "DCC is not enabled for this merchant",
                "DCC_NOT_ENABLED_FOR_MERCHANT",
                "Validation");
        }

        // Validate spread rate
        var spreadRate = merchant.DccMarkupRate;
        if (spreadRate < MinSpreadRate || spreadRate > MaxSpreadRate)
        {
            _logger.LogError(
                "Invalid DCC spread rate for merchant {MerchantId}: {SpreadRate}. Must be between {Min} and {Max}",
                merchantId, spreadRate, MinSpreadRate, MaxSpreadRate);
            return Result<DccOffer>.Failure(
                $"DCC spread rate must be between {MinSpreadRate:P} and {MaxSpreadRate:P}",
                "DCC_INVALID_SPREAD_RATE",
                "Validation");
        }

        // Get base exchange rate
        var exchangeRateResult = await _exchangeRateService.GetExchangeRateAsync(
            merchantCurrency, cardholderCurrency, ct);

        if (!exchangeRateResult.IsSuccess)
        {
            _logger.LogError(
                "Failed to get exchange rate for {From} -> {To}: {Error}",
                merchantCurrency, cardholderCurrency, exchangeRateResult.Error);
            return Result<DccOffer>.Failure(
                "Exchange rate service is temporarily unavailable",
                "DCC_RATE_SERVICE_UNAVAILABLE",
                "External");
        }

        var baseExchangeRate = exchangeRateResult.Value;

        // Calculate DCC offer
        var totalRate = baseExchangeRate * (1 + spreadRate);
        var cardholderAmount = Math.Round(merchantAmount * totalRate, 4); // 4 decimal places
        var markupAmount = Math.Round(merchantAmount * baseExchangeRate * spreadRate, 4);

        var offer = new DccOffer(
            merchantAmount: merchantAmount,
            merchantCurrency: merchantCurrency,
            cardholderAmount: cardholderAmount,
            cardholderCurrency: cardholderCurrency,
            exchangeRate: baseExchangeRate,
            spreadRate: spreadRate,
            markupAmount: markupAmount,
            totalRate: totalRate,
            validUntil: DateTime.UtcNow.Add(OfferValidityPeriod)
        );

        _logger.LogInformation(
           "DCC offer calculated: CardholderAmount={CardholderAmount}, ExchangeRate={ExchangeRate}, SpreadRate={SpreadRate}, ValidUntil={ValidUntil}",
            cardholderAmount, baseExchangeRate, spreadRate, offer.ValidUntil);

        return Result<DccOffer>.Success(offer);
    }

    public async Task<Result<bool>> IsDccEligibleAsync(
        string binNumber,
        string merchantCurrency,
        Guid merchantId,
        CancellationToken ct = default)
    {
        _logger.LogInformation(
            "Checking DCC eligibility: BIN={BIN}, MerchantCurrency={MerchantCurrency}, MerchantId={MerchantId}",
            binNumber, merchantCurrency, merchantId);

        // Get merchant configuration
        var merchant = await _context.Merchants.FindAsync(new object[] { merchantId }, ct);
        if (merchant == null || !merchant.DccEnabled)
        {
            _logger.LogInformation("DCC not eligible: merchant not found or DCC disabled");
            return Result<bool>.Success(false);
        }

        // TODO: Get card currency from BIN lookup
        // For now, we'll return false to avoid errors
        // In the future, this should query a BIN database or external API
        
        _logger.LogWarning("BIN-based card currency detection not yet implemented");
        return Result<bool>.Success(false);
    }
}

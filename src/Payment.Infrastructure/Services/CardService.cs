using System;
using System.Threading;
using System.Threading.Tasks;
using Payment.Application.Interfaces;
using Payment.Domain.Entities;
using Payment.Domain.Enums;
using Payment.Domain.Interfaces;

namespace Payment.Infrastructure.Services;

public class CardService : ICardService
{
    private readonly IBinService _binService;
    private readonly IRepository<Card> _cardRepository;
    private readonly IAppDbContext _dbContext;

    public CardService(
        IBinService binService, 
        IRepository<Card> cardRepository,
        IAppDbContext dbContext)
    {
        _binService = binService;
        _cardRepository = cardRepository;
        _dbContext = dbContext;
    }

    public async Task<Card> CreateCardInstanceAsync(
        string pan,
        string holderName,
        short expireMonth,
        short expireYear,
        Guid? buyerId = null,
        CancellationToken ct = default)
    {
        // 1. Temel Veriler
        var last4 = pan.Length >= 4 ? pan[^4..] : "";
        var binCode = pan.Length >= 6 ? pan[..6] : "";

        // 2. BIN Sorgulama
        var binResult = await _binService.GetBinInfoAsync(binCode, ct);
        
        CardBrand? brand = null;
        CardType? type = null;
        CardAssociation? association = null;

        if (binResult.IsSuccess && binResult.Value != null)
        {
            if (Enum.TryParse<CardBrand>(binResult.Value.CardBrand, true, out var parsedBrand))
            {
                brand = parsedBrand;
            }

            if (Enum.TryParse<CardType>(binResult.Value.CardType, true, out var parsedType))
            {
                type = parsedType;
            }
            
            // Association tespiti (Basit mantık veya BIN servisinden gelebilir)
            if (pan.StartsWith("4")) association = CardAssociation.Visa;
            else if (pan.StartsWith("5")) association = CardAssociation.MasterCard;
            else if (pan.StartsWith("3")) association = CardAssociation.Amex;
            else if (pan.StartsWith("9")) association = CardAssociation.Troy;
        }
        else 
        {
            // Fallback: BIN bulunamazsa basit mantık
            brand = CardBrand.Other;
            if (pan.StartsWith("4")) 
            {
                association = CardAssociation.Visa;
                brand = CardBrand.Other;
            }
            else if (pan.StartsWith("5")) 
            {
                association = CardAssociation.MasterCard;
                brand = CardBrand.Other;
            }
            else if (pan.StartsWith("3")) association = CardAssociation.Amex;
            else if (pan.StartsWith("9")) association = CardAssociation.Troy;
        }

        // 3. Kart Objesini Oluşturma (Henüz DB'ye kayıt yok)
        var cardToken = Guid.NewGuid().ToString("N"); 

        var card = new Card(
            cardToken: cardToken,
            last4: last4,
            binNumber: int.TryParse(binCode, out var b) ? b : 0,
            buyerId: buyerId,
            cardAssociation: association,
            cardBrand: brand,
            cardType: type,
            expiryMonth: expireMonth,
            expiryYear: expireYear,
            holderName: holderName
        );

        return card;
    }

    public async Task<Card> SaveCardAsync(Card card, CancellationToken ct = default)
    {
        await _cardRepository.AddAsync(card, ct);
        await _dbContext.SaveChangesAsync(ct);
        return card;
    }

    public string MaskPan(string pan, string? last4 = null)
    {
        // Centralized PAN masking logic - used across all payment flows
        if (string.IsNullOrEmpty(pan))
        {
            return string.Empty;
        }

        // If PAN is too short, return as-is (test cards, invalid cards)
        if (pan.Length <= 10)
        {
            return pan;
        }

        // Use provided last4 or extract from PAN
        var lastFour = last4 ?? (pan.Length >= 4 ? pan[^4..] : "");

        // Format: 123456******1234
        return $"{pan[..6]}******{lastFour}";
    }
}

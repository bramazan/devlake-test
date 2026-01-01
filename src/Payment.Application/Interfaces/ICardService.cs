using System;
using System.Threading;
using System.Threading.Tasks;
using Payment.Domain.Entities;

namespace Payment.Application.Interfaces;

public interface ICardService
{
    Task<Card> CreateCardInstanceAsync(
        string pan, 
        string holderName, 
        short expireMonth, 
        short expireYear, 
        Guid? buyerId = null, 
        CancellationToken ct = default);

    Task<Card> SaveCardAsync(Card card, CancellationToken ct = default);
}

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

    /// <summary>
    /// Masks a PAN (Primary Account Number) for secure display/logging.
    /// Centralized masking logic for all card number handling.
    /// </summary>
    /// <param name="pan">Full PAN</param>
    /// <param name="last4">Last 4 digits (optional, extracted from PAN if not provided)</param>
    /// <returns>Masked PAN in format: 123456******1234</returns>
    string MaskPan(string pan, string? last4 = null);
}

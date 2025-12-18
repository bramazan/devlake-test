namespace Payment.Application.Interfaces;

public interface IAnonymizationService
{
    Task AnonymizeMerchantAsync(Guid merchantId, CancellationToken cancellationToken = default);
    // Task AnonymizeBuyerAsync(Guid buyerId, CancellationToken cancellationToken = default); // Not in MVP scope yet, but good to have
}

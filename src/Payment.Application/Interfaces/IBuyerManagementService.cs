using Payment.Domain.Entities;
using Payment.Domain.Models;
using ContractV1 = Payment.Contract.V1.Payments;

namespace Payment.Application.Interfaces;

/// <summary>
/// Centralized service for buyer and address management.
/// Eliminates code duplication in buyer/address creation across payment flows.
/// </summary>
public interface IBuyerManagementService
{
    /// <summary>
    /// Creates buyer entity with billing and shipping addresses if provided.
    /// Handles all address creation and relationship setup.
    /// </summary>
    /// <param name="buyerInfo">Buyer information from request</param>
    /// <param name="billingAddress">Billing address information (optional)</param>
    /// <param name="shippingAddress">Shipping address information (optional)</param>
    /// <param name="transactionId">Associated transaction ID</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>Created Buyer entity with addresses, or null if no buyer info provided</returns>
    Task<Buyer?> CreateBuyerWithAddressesAsync(
        ContractV1.BuyerDto? buyerInfo,
        ContractV1.AddressInfo? billingAddress,
        ContractV1.AddressInfo? shippingAddress,
        Guid transactionId,
        CancellationToken ct = default);

    /// <summary>
    /// Creates buyer entity with billing and shipping addresses from domain models.
    /// </summary>
    Task<Buyer?> CreateBuyerWithAddressesAsync(
        BuyerInfo? buyerInfo,
        AddressInfo? billingAddress,
        AddressInfo? shippingAddress,
        Guid transactionId,
        CancellationToken ct = default);
}

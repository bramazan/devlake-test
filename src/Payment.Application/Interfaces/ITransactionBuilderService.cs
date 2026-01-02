using Payment.Domain.Entities;
using ContractV1 = Payment.Contract.V1.Payments;

namespace Payment.Application.Interfaces;

/// <summary>
/// Centralized service for building transaction entities.
/// Handles transaction creation and basket item management.
/// </summary>
public interface ITransactionBuilderService
{
    /// <summary>
    /// Builds a transaction entity from payment request data.
    /// </summary>
    /// <param name="merchantId">Merchant ID</param>
    /// <param name="connectorConfigId">Connector configuration ID</param>
    /// <param name="request">Payment contract request</param>
    /// <param name="cardEntity">Card entity</param>
    /// <param name="maskedPan">Masked PAN</param>
    /// <param name="bankCode">Bank code</param>
    /// <param name="is3DSecure">Whether this is 3D Secure transaction</param>
    /// <returns>Built Transaction entity</returns>
    Transaction BuildTransaction(
        Guid merchantId,
        Guid connectorConfigId,
        ContractV1.PaymentContractRequest request,
        Card cardEntity,
        string maskedPan,
        string? bankCode,
        bool is3DSecure);

    /// <summary>
    /// Adds basket items to the transaction.
    /// </summary>
    /// <param name="transaction">Transaction entity</param>
    /// <param name="basketItems">Basket items from request</param>
    /// <param name="ct">Cancellation token</param>
    Task AddBasketItemsAsync(
        Transaction transaction,
        List<ContractV1.BasketItemDto>? basketItems,
        CancellationToken ct = default);
}

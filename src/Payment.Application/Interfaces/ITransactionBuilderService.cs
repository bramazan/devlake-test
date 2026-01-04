using Payment.Domain.Entities;
using Payment.Domain.Models;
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
    Transaction BuildTransaction(
        Guid merchantId,
        Guid connectorConfigId,
        ContractV1.PaymentContractRequest request,
        Card cardEntity,
        string maskedPan,
        string? bankCode,
        bool is3DSecure);

    /// <summary>
    /// Builds a transaction entity from domain payment request data.
    /// </summary>
    Transaction BuildTransaction(
        Guid merchantId,
        Guid connectorConfigId,
        Init3DPaymentRequest request,
        Card cardEntity,
        string maskedPan,
        string? bankCode,
        bool is3DSecure);

    /// <summary>
    /// Adds basket items to the transaction.
    /// </summary>
    Task AddBasketItemsAsync(
        Transaction transaction,
        List<ContractV1.BasketItemDto>? basketItems,
        CancellationToken ct = default);

    /// <summary>
    /// Adds basket items to the transaction from domain model.
    /// </summary>
    Task AddBasketItemsAsync(
        Transaction transaction,
        IList<BasketItemInfo>? basketItems,
        CancellationToken ct = default);
}

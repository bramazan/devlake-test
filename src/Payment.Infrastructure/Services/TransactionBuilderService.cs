using Microsoft.Extensions.Logging;
using Payment.Application.Interfaces;
using Payment.Domain.Entities;
using Payment.Domain.Enums;
using Payment.Domain.Models;
using ContractV1 = Payment.Contract.V1.Payments;

namespace Payment.Infrastructure.Services;

/// <summary>
/// Centralized service for building transaction entities.
/// Handles transaction creation and basket item management.
/// </summary>
public class TransactionBuilderService : ITransactionBuilderService
{
    private readonly IAppDbContext _dbContext;
    private readonly ILogger<TransactionBuilderService> _logger;

    public TransactionBuilderService(
        IAppDbContext dbContext,
        ILogger<TransactionBuilderService> logger)
    {
        _dbContext = dbContext;
        _logger = logger;
    }

    public Transaction BuildTransaction(
        Guid merchantId,
        Guid connectorConfigId,
        ContractV1.PaymentContractRequest request,
        Card cardEntity,
        string maskedPan,
        string? bankCode,
        bool is3DSecure)
    {
        var transaction = new Transaction(
            merchantId: merchantId,
            connectorConfigId: connectorConfigId,
            basketId: request.BasketId,
            amount: request.Amount.Amount,
            currency: request.Amount.Currency,
            operationType: OperationType.Sale,
            paymentType: PaymentType.Card,
            installmentCount: (short)request.Installment,
            is3DSecure: is3DSecure,
            externalId: request.ExternalId,
            bankCode: bankCode,
            maskedCardNumber: maskedPan,
            cardBrand: cardEntity.CardBrand ?? CardBrand.Other,
            cardHolderName: cardEntity.HolderName ?? "",
            description: request.Description
        );

        _logger.LogInformation(
            "Transaction built: Id={TransactionId}, MerchantId={MerchantId}, Amount={Amount}, Currency={Currency}, Is3D={Is3D}",
            transaction.Id, merchantId, request.Amount.Amount, request.Amount.Currency, is3DSecure);

        return transaction;
    }

    public Transaction BuildTransaction(
        Guid merchantId,
        Guid connectorConfigId,
        Init3DPaymentRequest request,
        Card cardEntity,
        string maskedPan,
        string? bankCode,
        bool is3DSecure)
    {
        var transaction = new Transaction(
            merchantId: merchantId,
            connectorConfigId: connectorConfigId,
            basketId: request.BasketId,
            amount: request.Amount.Amount,
            currency: request.Amount.Currency,
            operationType: OperationType.Sale,
            paymentType: PaymentType.Card,
            installmentCount: (short)(request.Installment ?? 1),
            is3DSecure: is3DSecure,
            externalId: request.ExternalId,
            bankCode: bankCode,
            maskedCardNumber: maskedPan,
            cardBrand: cardEntity.CardBrand ?? CardBrand.Other,
            cardHolderName: cardEntity.HolderName ?? "",
            description: request.Description
        );

        _logger.LogInformation(
            "Transaction built (Domain): Id={TransactionId}, MerchantId={MerchantId}, Amount={Amount}, Currency={Currency}, Is3D={Is3D}",
            transaction.Id, merchantId, request.Amount.Amount, request.Amount.Currency, is3DSecure);

        return transaction;
    }

    public async Task AddBasketItemsAsync(
        Transaction transaction,
        List<ContractV1.BasketItemDto>? basketItems,
        CancellationToken ct = default)
    {
        if (basketItems == null || !basketItems.Any())
        {
            _logger.LogDebug("No basket items to add for transaction {TransactionId}", transaction.Id);
            return;
        }

        foreach (var item in basketItems)
        {
            var basketItem = new BasketItem(
                transactionId: transaction.Id,
                name: item.Name,
                price: item.Price,
                quantity: (short)item.Quantity,
                externalId: item.Id
            );

            _dbContext.BasketItems.Add(basketItem);
        }

        _logger.LogInformation(
            "{Count} basket items added for transaction {TransactionId}",
            basketItems.Count, transaction.Id);

        await Task.CompletedTask;
    }

    public async Task AddBasketItemsAsync(
        Transaction transaction,
        IList<BasketItemInfo>? basketItems,
        CancellationToken ct = default)
    {
        if (basketItems == null || !basketItems.Any())
        {
            _logger.LogDebug("No basket items (Domain) to add for transaction {TransactionId}", transaction.Id);
            return;
        }

        foreach (var item in basketItems)
        {
            var basketItem = new BasketItem(
                transactionId: transaction.Id,
                name: item.Name ?? "",
                price: item.Price?.Amount ?? 0,
                quantity: (short)item.Quantity,
                externalId: item.Id
            );

            _dbContext.BasketItems.Add(basketItem);
        }

        _logger.LogInformation(
            "{Count} basket items (Domain) added for transaction {TransactionId}",
            basketItems.Count, transaction.Id);

        await Task.CompletedTask;
    }
}

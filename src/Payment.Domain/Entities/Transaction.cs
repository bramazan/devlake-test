using Payment.Domain.Common;
using Payment.Domain.ValueObjects;

namespace Payment.Domain.Entities;

public class Transaction : BaseEntity, IAggregateRoot
{
    public Guid MerchantId { get; private set; }
    public string OrderId { get; private set; }
    public Money Amount { get; private set; }
    public string CardNumberMasked { get; private set; }
    public string CardHolderName { get; private set; }
    public TransactionStatus Status { get; private set; }
    public string? BankResponseCode { get; private set; }
    public string? BankResponseMessage { get; private set; }
    public string? BankTransactionId { get; private set; }

    private Transaction() { } // For EF Core

    public Transaction(Guid merchantId, string orderId, Money amount, string cardNumberMasked, string cardHolderName)
    {
        MerchantId = merchantId;
        OrderId = orderId;
        Amount = amount;
        CardNumberMasked = cardNumberMasked;
        CardHolderName = cardHolderName;
        Status = TransactionStatus.Created;
    }

    public void MarkAsProcessing()
    {
        Status = TransactionStatus.Processing;
    }

    public void MarkAsAuthorized(string bankTransactionId)
    {
        Status = TransactionStatus.Authorized;
        BankTransactionId = bankTransactionId;
    }

    public void MarkAsCompleted()
    {
        Status = TransactionStatus.Completed;
    }

    public void MarkAsFailed(string code, string message)
    {
        Status = TransactionStatus.Failed;
        BankResponseCode = code;
        BankResponseMessage = message;
    }
}

public enum TransactionStatus
{
    Created,
    Processing,
    Authorized,
    Completed,
    Failed,
    Refunded,
    Canceled
}
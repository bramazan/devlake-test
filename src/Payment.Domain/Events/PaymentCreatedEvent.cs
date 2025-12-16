using Payment.Domain.Common;

namespace Payment.Domain.Events;

public class PaymentCreatedEvent : IDomainEvent
{
    public Guid TransactionId { get; }
    public Guid MerchantId { get; }
    public decimal Amount { get; }
    public string Currency { get; }
    public string OrderId { get; }
    public DateTime OccurredOn { get; }

    public PaymentCreatedEvent(Guid transactionId, Guid merchantId, decimal amount, string currency, string orderId)
    {
        TransactionId = transactionId;
        MerchantId = merchantId;
        Amount = amount;
        Currency = currency;
        OrderId = orderId;
        OccurredOn = DateTime.UtcNow;
    }
}

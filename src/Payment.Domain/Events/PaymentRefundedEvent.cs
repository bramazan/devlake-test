using Payment.Domain.Common;

namespace Payment.Domain.Events;

public class PaymentRefundedEvent : IDomainEvent
{
    public Guid TransactionId { get; }
    public Guid MerchantId { get; }
    public decimal Amount { get; }
    public string Currency { get; }
    public DateTime OccurredOn { get; }

    public PaymentRefundedEvent(Guid transactionId, Guid merchantId, decimal amount, string currency)
    {
        TransactionId = transactionId;
        MerchantId = merchantId;
        Amount = amount;
        Currency = currency;
        OccurredOn = DateTime.UtcNow;
    }
}

using Payment.Domain.Common;

namespace Payment.Domain.Events;

public class PaymentFailedEvent : IDomainEvent
{
    public Guid TransactionId { get; }
    public Guid MerchantId { get; }
    public string ErrorCode { get; }
    public string ErrorMessage { get; }
    public DateTime OccurredOn { get; }

    public PaymentFailedEvent(Guid transactionId, Guid merchantId, string errorCode, string errorMessage)
    {
        TransactionId = transactionId;
        MerchantId = merchantId;
        ErrorCode = errorCode;
        ErrorMessage = errorMessage;
        OccurredOn = DateTime.UtcNow;
    }
}

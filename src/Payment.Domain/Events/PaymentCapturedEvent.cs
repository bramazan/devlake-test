using Payment.Domain.Common;

namespace Payment.Domain.Events;

public record PaymentCapturedEvent(
    Guid TransactionId,
    Guid CaptureId,
    Guid MerchantId,
    decimal Amount,
    string Currency,
    bool IsFullCapture,
    string? Reason,
    DateTime OccurredOn
) : IDomainEvent;

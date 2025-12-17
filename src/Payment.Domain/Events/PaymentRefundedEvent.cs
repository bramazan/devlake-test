using Payment.Domain.Common;

namespace Payment.Domain.Events;

public record PaymentRefundedEvent(
    Guid TransactionId,
    Guid RefundId,
    Guid MerchantId,
    decimal Amount,
    string Currency,
    bool IsFullRefund,
    string? Reason,
    DateTime OccurredOn
) : IDomainEvent;

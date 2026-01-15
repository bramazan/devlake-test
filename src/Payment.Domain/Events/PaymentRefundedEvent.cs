using Payment.Domain.Common;

namespace Payment.Domain.Events;

public record PaymentRefundedEvent(
    Guid TransactionId,
    Guid MerchantId,
    decimal Amount,
    string Currency,
    string? Reason
) : IDomainEvent;

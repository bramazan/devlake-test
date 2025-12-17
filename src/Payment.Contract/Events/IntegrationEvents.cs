using System;

namespace Payment.Contract.Events;

public record ThreeDInitiatedEvent(
    Guid TransactionId,
    Guid MerchantId,
    decimal Amount,
    string Currency,
    DateTime CreatedDate
);

public record ThreeDCallbackReceivedEvent(
    Guid TransactionId,
    string MdStatus,
    DateTime ReceivedDate
);

public record ThreeDCompletedEvent(
    Guid TransactionId,
    bool Success,
    DateTime CompletedDate
);

public record PaymentFailedEvent(
    Guid TransactionId,
    string ErrorCode,
    string ErrorMessage,
    DateTime FailedDate
);

public record ThreeDTimeoutEvent(
    Guid TransactionId
);

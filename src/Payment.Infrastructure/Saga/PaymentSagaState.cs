using MassTransit;
using System;

namespace Payment.Infrastructure.Saga;

public class PaymentSagaState : SagaStateMachineInstance
{
    public Guid CorrelationId { get; set; }
    public string CurrentState { get; set; } = null!;
    public Guid TransactionId { get; set; }
    public Guid MerchantId { get; set; }
    public decimal Amount { get; set; }
    public string Currency { get; set; } = null!;
    public DateTime CreatedDate { get; set; }
    public DateTime UpdatedDate { get; set; }
    public Guid? ExpirationId { get; set; } // For timeout scheduling
    public byte[] RowVersion { get; set; } = null!;
}

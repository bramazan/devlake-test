using MassTransit;
using Payment.Domain.Events;
using Payment.Domain.Interfaces;

namespace Payment.Workflow.Consumers.Ledger;

public class PaymentRefundedLedgerConsumer : IConsumer<PaymentRefundedEvent>
{
    private readonly ILedgerService _ledgerService;
    private readonly ILogger<PaymentRefundedLedgerConsumer> _logger;

    public PaymentRefundedLedgerConsumer(ILedgerService ledgerService, ILogger<PaymentRefundedLedgerConsumer> logger)
    {
        _ledgerService = ledgerService;
        _logger = logger;
    }

    public async Task Consume(ConsumeContext<PaymentRefundedEvent> context)
    {
        var @event = context.Message;
        _logger.LogInformation("Processing ledger recording for refund {RefundId}", @event.RefundId);
        
        var result = await _ledgerService.RecordRefundAsync(@event.TransactionId, @event.RefundId, @event.Amount, @event.Currency);
        
        if (!result.IsSuccess)
        {
            _logger.LogError("Failed to record ledger for refund {RefundId}: {Error}", @event.RefundId, result.ErrorMessage);
            throw new Exception($"Ledger recording failed: {result.ErrorMessage}");
        }
    }
}

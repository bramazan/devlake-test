using MassTransit;
using Payment.Domain.Events;
using Payment.Domain.Interfaces;

namespace Payment.Workflow.Consumers.Ledger;

public class PaymentCompletedLedgerConsumer : IConsumer<PaymentCompletedEvent>
{
    private readonly ILedgerService _ledgerService;
    private readonly ILogger<PaymentCompletedLedgerConsumer> _logger;

    public PaymentCompletedLedgerConsumer(ILedgerService ledgerService, ILogger<PaymentCompletedLedgerConsumer> logger)
    {
        _ledgerService = ledgerService;
        _logger = logger;
    }

    public async Task Consume(ConsumeContext<PaymentCompletedEvent> context)
    {
        var @event = context.Message;
        _logger.LogInformation("Processing ledger recording for payment {TransactionId}", @event.TransactionId);
        
        var result = await _ledgerService.RecordPaymentAsync(@event.TransactionId, @event.Amount, @event.Currency);
        
        if (!result.IsSuccess)
        {
            _logger.LogError("Failed to record ledger for payment {TransactionId}: {Error}", @event.TransactionId, result.ErrorMessage);
            // MassTransit will retry based on policy
            throw new Exception($"Ledger recording failed: {result.ErrorMessage}");
        }
    }
}

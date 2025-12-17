using MassTransit;
using Payment.Contract.Events;
using System;

namespace Payment.Infrastructure.Saga;

public class PaymentSaga : MassTransitStateMachine<PaymentSagaState>
{
    public State ThreeDInitiated { get; private set; } = null!;
    public State ThreeDPending { get; private set; } = null!;
    public State ThreeDCompleted { get; private set; } = null!;
    public State Failed { get; private set; } = null!;

    public Event<ThreeDInitiatedEvent> ThreeDInitiatedEvent { get; private set; } = null!;
    public Event<ThreeDCallbackReceivedEvent> ThreeDCallbackReceivedEvent { get; private set; } = null!;
    public Event<ThreeDCompletedEvent> ThreeDCompletedEvent { get; private set; } = null!;
    public Event<PaymentFailedEvent> PaymentFailedEvent { get; private set; } = null!;
    public Schedule<PaymentSagaState, ThreeDTimeoutEvent> ThreeDTimeout { get; private set; } = null!;

    public PaymentSaga()
    {
        InstanceState(x => x.CurrentState);

        Event(() => ThreeDInitiatedEvent, x => x.CorrelateById(m => m.Message.TransactionId));
        Event(() => ThreeDCallbackReceivedEvent, x => x.CorrelateById(m => m.Message.TransactionId));
        Event(() => ThreeDCompletedEvent, x => x.CorrelateById(m => m.Message.TransactionId));
        Event(() => PaymentFailedEvent, x => x.CorrelateById(m => m.Message.TransactionId));

        Schedule(() => ThreeDTimeout, x => x.ExpirationId, x =>
        {
            x.Delay = TimeSpan.FromMinutes(5);
            x.Received = e => e.CorrelateById(m => m.Message.TransactionId);
        });

        Initially(
            When(ThreeDInitiatedEvent)
                .Then(context =>
                {
                    context.Saga.TransactionId = context.Message.TransactionId;
                    context.Saga.MerchantId = context.Message.MerchantId;
                    context.Saga.Amount = context.Message.Amount;
                    context.Saga.Currency = context.Message.Currency;
                    context.Saga.CreatedDate = DateTime.UtcNow;
                    context.Saga.UpdatedDate = DateTime.UtcNow;
                })
                .TransitionTo(ThreeDInitiated)
                .Schedule(ThreeDTimeout, context => new ThreeDTimeoutEvent(context.Saga.CorrelationId))
        );

        During(ThreeDInitiated,
            When(ThreeDCallbackReceivedEvent)
                .Then(context =>
                {
                    context.Saga.UpdatedDate = DateTime.UtcNow;
                })
                .TransitionTo(ThreeDPending),
            When(ThreeDTimeout.Received)
                .Then(context =>
                {
                    context.Saga.UpdatedDate = DateTime.UtcNow;
                })
                .Publish(context => new PaymentFailedEvent(
                    context.Saga.TransactionId,
                    "TIMEOUT",
                    "3D Secure process timed out",
                    DateTime.UtcNow
                ))
                .TransitionTo(Failed)
                .Finalize()
        );

        During(ThreeDPending,
            When(ThreeDCompletedEvent)
                .Unschedule(ThreeDTimeout)
                .Then(context =>
                {
                    context.Saga.UpdatedDate = DateTime.UtcNow;
                })
                .TransitionTo(ThreeDCompleted)
                .Finalize(),
            When(PaymentFailedEvent)
                .Unschedule(ThreeDTimeout)
                .Then(context =>
                {
                    context.Saga.UpdatedDate = DateTime.UtcNow;
                })
                .TransitionTo(Failed)
                .Finalize()
        );

        SetCompletedWhenFinalized();
    }
}

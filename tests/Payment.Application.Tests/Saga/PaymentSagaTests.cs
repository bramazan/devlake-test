using System;
using System.Threading.Tasks;
using MassTransit;
using MassTransit.Testing;
using Microsoft.Extensions.DependencyInjection;
using Payment.Contract.Events;
using Payment.Infrastructure.Saga;
using Xunit;

namespace Payment.Application.Tests.Saga;

public class PaymentSagaTests
{
    [Fact]
    public async Task Should_Transition_To_ThreeDInitiated_When_Initiated()
    {
        await using var provider = new ServiceCollection()
            .AddMassTransitTestHarness(x =>
            {
                x.AddSagaStateMachine<PaymentSaga, PaymentSagaState>();
            })
            .BuildServiceProvider(true);

        var harness = provider.GetRequiredService<ITestHarness>();

        await harness.Start();

        var transactionId = Guid.NewGuid();
        var merchantId = Guid.NewGuid();

        await harness.Bus.Publish(new ThreeDInitiatedEvent(
            transactionId,
            merchantId,
            100m,
            "TRY",
            DateTime.UtcNow
        ));

        Assert.True(await harness.Consumed.Any<ThreeDInitiatedEvent>());
        
        var sagaHarness = harness.GetSagaStateMachineHarness<PaymentSaga, PaymentSagaState>();
        
        Assert.True(await sagaHarness.Consumed.Any<ThreeDInitiatedEvent>());
        Assert.True(await sagaHarness.Created.Any(x => x.CorrelationId == transactionId));

        var instance = sagaHarness.Created.Contains(transactionId);
        Assert.NotNull(instance);
        Assert.Equal(sagaHarness.StateMachine.ThreeDInitiated.Name, instance.CurrentState);
        Assert.Equal(100m, instance.Amount);
        Assert.Equal("TRY", instance.Currency);
    }

    [Fact]
    public async Task Should_Transition_To_ThreeDPending_When_CallbackReceived()
    {
        await using var provider = new ServiceCollection()
            .AddMassTransitTestHarness(x =>
            {
                x.AddSagaStateMachine<PaymentSaga, PaymentSagaState>();
            })
            .BuildServiceProvider(true);

        var harness = provider.GetRequiredService<ITestHarness>();
        await harness.Start();

        var transactionId = Guid.NewGuid();

        // Start saga
        await harness.Bus.Publish(new ThreeDInitiatedEvent(
            transactionId,
            Guid.NewGuid(),
            100m,
            "TRY",
            DateTime.UtcNow
        ));

        var sagaHarness = harness.GetSagaStateMachineHarness<PaymentSaga, PaymentSagaState>();
        Assert.True(await sagaHarness.Created.Any(x => x.CorrelationId == transactionId));

        // Send callback
        await harness.Bus.Publish(new ThreeDCallbackReceivedEvent(
            transactionId,
            "1",
            DateTime.UtcNow
        ));

        Assert.True(await sagaHarness.Consumed.Any<ThreeDCallbackReceivedEvent>());
        
        var instance = sagaHarness.Created.Contains(transactionId);
        Assert.NotNull(instance);
        Assert.Equal(sagaHarness.StateMachine.ThreeDPending.Name, instance.CurrentState);
    }

    [Fact]
    public async Task Should_Transition_To_ThreeDCompleted_When_Completed()
    {
        await using var provider = new ServiceCollection()
            .AddMassTransitTestHarness(x =>
            {
                x.AddSagaStateMachine<PaymentSaga, PaymentSagaState>();
            })
            .BuildServiceProvider(true);

        var harness = provider.GetRequiredService<ITestHarness>();
        await harness.Start();

        var transactionId = Guid.NewGuid();

        // Start saga
        await harness.Bus.Publish(new ThreeDInitiatedEvent(
            transactionId,
            Guid.NewGuid(),
            100m,
            "TRY",
            DateTime.UtcNow
        ));

        // Send callback
        await harness.Bus.Publish(new ThreeDCallbackReceivedEvent(
            transactionId,
            "1",
            DateTime.UtcNow
        ));

        // Send complete
        await harness.Bus.Publish(new ThreeDCompletedEvent(
            transactionId,
            true,
            DateTime.UtcNow
        ));

        var sagaHarness = harness.GetSagaStateMachineHarness<PaymentSaga, PaymentSagaState>();
        Assert.True(await sagaHarness.Consumed.Any<ThreeDCompletedEvent>());
        
        var instance = sagaHarness.Created.Contains(transactionId);
        Assert.NotNull(instance);
        Assert.Equal(sagaHarness.StateMachine.Final.Name, instance.CurrentState);
    }
}

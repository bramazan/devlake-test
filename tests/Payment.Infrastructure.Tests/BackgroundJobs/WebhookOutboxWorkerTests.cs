using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Moq;
using Payment.Domain.Interfaces;
using Payment.Infrastructure.BackgroundJobs;
using Payment.Infrastructure.Persistence;
using Payment.Domain.Entities;
using Payment.Application.Interfaces;
using Xunit;

namespace Payment.Infrastructure.Tests.BackgroundJobs;

public class WebhookOutboxWorkerTests
{
    private readonly Mock<IServiceProvider> _serviceProviderMock;
    private readonly Mock<IServiceScopeFactory> _serviceScopeFactoryMock;
    private readonly Mock<IServiceScope> _serviceScopeMock;
    private readonly Mock<IWebhookService> _webhookServiceMock;
    private readonly Mock<ILogger<WebhookOutboxWorker>> _loggerMock;
    private readonly ApplicationDbContext _dbContext;

    public WebhookOutboxWorkerTests()
    {
        _serviceProviderMock = new Mock<IServiceProvider>();
        _serviceScopeFactoryMock = new Mock<IServiceScopeFactory>();
        _serviceScopeMock = new Mock<IServiceScope>();
        _webhookServiceMock = new Mock<IWebhookService>();
        _loggerMock = new Mock<ILogger<WebhookOutboxWorker>>();

        // Setup DbContext
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;
        
        // Use a mock DomainEventDispatcher as it is required by constructor
        var dispatcherMock = new Mock<IDomainEventDispatcher>();
        _dbContext = new ApplicationDbContext(options, dispatcherMock.Object);

        // Setup Service Scope
        _serviceScopeFactoryMock.Setup(x => x.CreateScope()).Returns(_serviceScopeMock.Object);
        _serviceProviderMock.Setup(x => x.GetService(typeof(IServiceScopeFactory))).Returns(_serviceScopeFactoryMock.Object);
        _serviceScopeMock.Setup(x => x.ServiceProvider).Returns(_serviceProviderMock.Object); // Self-reference for simplicity inside scope

        // Setup Service Resolution inside Loop
        // Note: The worker calls _serviceProvider.CreateScope(), then scope.ServiceProvider.GetRequiredService...
        // So the worker needs IServiceProvider injected.
        
        // Wait, the worker creates scope from the INJECTED provider.
        // So injected provider must resolve IServiceScopeFactory? Usually GetService<IServiceScopeFactory> is used by extension method CreateScope.
        
        // Actually, CreateScope extension method resolves IServiceScopeFactory.
        
        // Logic:
        // worker._serviceProvider.CreateScope() -> calls GetService(typeof(IServiceScopeFactory)) on _serviceProviderMock.
        // returns _serviceScopeFactoryMock.Object.
        // factory.CreateScope() returns _serviceScopeMock.Object.
        // scope.ServiceProvider returns... we need a scoped provider.
        var scopedProviderMock = new Mock<IServiceProvider>();
        _serviceScopeMock.Setup(x => x.ServiceProvider).Returns(scopedProviderMock.Object);

        scopedProviderMock.Setup(x => x.GetService(typeof(ApplicationDbContext))).Returns(_dbContext);
        scopedProviderMock.Setup(x => x.GetService(typeof(IWebhookService))).Returns(_webhookServiceMock.Object);
    }

    [Fact]
    public async Task ExecuteAsync_ShouldSendPendingMessages_AndMarkPublished()
    {
        // Arrange
        var message = new WebhookOutboxMessage
        {
            Id = Guid.NewGuid(),
            EventType = "payment.succeeded",
            Payload = "{}",
            MerchantId = "mer_123",
            Status = WebhookStatus.Pending,
            OccurredOn = DateTime.UtcNow
        };
        _dbContext.WebhookOutboxMessages.Add(message);
        await _dbContext.SaveChangesAsync();

        var worker = new WebhookOutboxWorker(_serviceProviderMock.Object, _loggerMock.Object);
        var cancellationTokenSource = new CancellationTokenSource();
        cancellationTokenSource.CancelAfter(1000); 
        
        // Act
        var method = typeof(WebhookOutboxWorker).GetMethod("ProcessOutboxMessagesAsync", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
        if (method == null) throw new Exception("Method not found");

        await (Task)method.Invoke(worker, new object[] { CancellationToken.None });

        // Assert
        // We need to reload because the entity instance 'message' might be stale, 
        // and FindAsync might return the same stale instance if it's still tracked (it is).
        await _dbContext.Entry(message).ReloadAsync();
        
        Assert.Equal(WebhookStatus.Published, message.Status);
        // RetryCount should not increment on success
        Assert.Equal(0, message.RetryCount); 

        _webhookServiceMock.Verify(x => x.SendWebhookAsync("payment.succeeded", "{}", "mer_123"), Times.Once);
    }

    [Fact]
    public async Task ExecuteAsync_ShouldHandleFailure_AndIncrementRetry()
    {
         // Arrange
        var message = new WebhookOutboxMessage
        {
            Id = Guid.NewGuid(),
            EventType = "payment.failed",
            Payload = "{}",
            MerchantId = "mer_123",
            Status = WebhookStatus.Pending,
            OccurredOn = DateTime.UtcNow
        };
        _dbContext.WebhookOutboxMessages.Add(message);
        await _dbContext.SaveChangesAsync();

        _webhookServiceMock.Setup(x => x.SendWebhookAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>()))
            .ThrowsAsync(new Exception("Svix Error"));

        var worker = new WebhookOutboxWorker(_serviceProviderMock.Object, _loggerMock.Object);
        
        // Act
        var method = typeof(WebhookOutboxWorker).GetMethod("ProcessOutboxMessagesAsync", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
        await (Task)method.Invoke(worker, new object[] { CancellationToken.None });

        // Assert
        var updatedMessage = await _dbContext.WebhookOutboxMessages.FindAsync(message.Id);
        Assert.Equal(WebhookStatus.Failed, updatedMessage.Status);
        Assert.Equal(1, updatedMessage.RetryCount);
    }
}

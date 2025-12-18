using MassTransit;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Moq;
using Payment.Application.Interfaces;
using Payment.Domain.Entities;
using Payment.Domain.Interfaces;
using Payment.Infrastructure.Persistence;
using Payment.Infrastructure.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

namespace Payment.Infrastructure.Tests.Services;

public class DlqServiceTests
{
    private readonly Mock<IRepository<DeadLetterMessage>> _repositoryMock;
    private readonly Mock<IAppDbContext> _dbContextMock;
    private readonly Mock<IPublishEndpoint> _publishEndpointMock;
    private readonly Mock<ILogger<DlqService>> _loggerMock;
    private readonly DlqService _dlqService;

    public DlqServiceTests()
    {
        _repositoryMock = new Mock<IRepository<DeadLetterMessage>>();
        _dbContextMock = new Mock<IAppDbContext>();
        _publishEndpointMock = new Mock<IPublishEndpoint>();
        _loggerMock = new Mock<ILogger<DlqService>>();

        _dlqService = new DlqService(
            _repositoryMock.Object,
            _dbContextMock.Object,
            _publishEndpointMock.Object,
            _loggerMock.Object);
    }

    [Fact]
    public async Task GetMessageByIdAsync_ShouldReturnMessage_WhenExists()
    {
        // Arrange
        var messageId = Guid.NewGuid();
        var expectedMessage = new DeadLetterMessage("queue", "type", "body", "error", "stack", 0);
        
        // We can't easily mock private setters or constructor-set Ids without reflection or setting up the repo to return the object which has the ID.
        // Assuming GetByIdAsync returns the object we tell it to.
        _repositoryMock.Setup(x => x.GetByIdAsync(messageId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(expectedMessage);

        // Act
        var result = await _dlqService.GetMessageByIdAsync(messageId);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(expectedMessage, result);
    }

    [Fact]
    public async Task GetMessageByIdAsync_ShouldThrowException_WhenNotFound()
    {
        // Arrange
        var messageId = Guid.NewGuid();
        _repositoryMock.Setup(x => x.GetByIdAsync(messageId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((DeadLetterMessage?)null);

        // Act & Assert
        await Assert.ThrowsAsync<InvalidOperationException>(() => _dlqService.GetMessageByIdAsync(messageId));
    }

    [Fact]
    public async Task DeleteMessageAsync_ShouldMarkMessageAsDeleted()
    {
        // Arrange
        var messageId = Guid.NewGuid();
        var message = new DeadLetterMessage("queue", "type", "body", "error", "stack", 0);
        
        _repositoryMock.Setup(x => x.GetByIdAsync(messageId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(message);

        // Act
        await _dlqService.DeleteMessageAsync(messageId);

        // Assert
        Assert.Equal(DlqStatus.Deleted, message.Status);
        _repositoryMock.Verify(x => x.Update(message), Times.Once);
        _dbContextMock.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }
}

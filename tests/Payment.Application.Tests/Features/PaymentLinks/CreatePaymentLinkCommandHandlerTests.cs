using FluentAssertions;
using Moq;
using Moq;
using Payment.Application.Features.PaymentLinks.Commands.CreatePaymentLink;
using Payment.Application.Interfaces;
using Payment.Domain.Entities;
using Xunit;

namespace Payment.Application.Tests.Features.PaymentLinks;

public class CreatePaymentLinkCommandHandlerTests
{
    private readonly Mock<IAppDbContext> _mockContext;
    private readonly CreatePaymentLinkCommandHandler _handler;

    public CreatePaymentLinkCommandHandlerTests()
    {
        _mockContext = new Mock<IAppDbContext>();
        _handler = new CreatePaymentLinkCommandHandler(_mockContext.Object);
    }

    [Fact]
    public async Task Handle_ShouldCreatePaymentLink_WhenCommandIsValid()
    {
        // Arrange
        var command = new CreatePaymentLinkCommand
        {
            MerchantId = Guid.NewGuid(),
            Amount = 100,
            Currency = "TRY",
            Description = "Test Link",
            InstallmentEnabled = true,
            ReferenceNumber = "REF123"
        };

        var paymentLinks = new List<PaymentLink>();
        
        // Mock DbSet Add
        var mockDbSet = new Mock<Microsoft.EntityFrameworkCore.DbSet<PaymentLink>>();
        mockDbSet.Setup(x => x.Add(It.IsAny<PaymentLink>())).Callback<PaymentLink>(paymentLinks.Add);
        
        _mockContext.Setup(c => c.PaymentLinks).Returns(mockDbSet.Object);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value.LinkToken.Should().NotBeNullOrEmpty();
        result.Value.PaymentUrl.Should().Contain(result.Value.LinkToken);
        
        paymentLinks.Should().ContainSingle();
        paymentLinks.First().MerchantId.Should().Be(command.MerchantId);
        paymentLinks.First().Status.Should().Be(Payment.Domain.Enums.PaymentLinkStatus.Active);
        
        _mockContext.Verify(c => c.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }
}

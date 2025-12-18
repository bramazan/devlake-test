using FluentAssertions;
using Moq;
using Payment.Application.Features.Merchants.Commands.UpdateSplitRules;
using Payment.Application.Interfaces;
using Payment.Contract.Common;
using Payment.Contract.V1.Merchants;
using Payment.Domain.Entities;
using Payment.Domain.Enums;
using Payment.Domain.ValueObjects;
using Payment.Domain.Interfaces;
using Xunit;

namespace Payment.Application.Tests.Features.Merchants.Commands.UpdateSplitRules;

public class UpdateSplitRulesHandlerTests
{
    private readonly Mock<IRepository<Merchant>> _merchantRepositoryMock;
    private readonly Mock<IAppDbContext> _dbContextMock;
    private readonly UpdateSplitRulesHandler _handler;

    public UpdateSplitRulesHandlerTests()
    {
        _merchantRepositoryMock = new Mock<IRepository<Merchant>>();
        _dbContextMock = new Mock<IAppDbContext>();
        _handler = new UpdateSplitRulesHandler(_merchantRepositoryMock.Object, _dbContextMock.Object);
    }

    [Fact]
    public async Task Handle_ShouldReturnMerchantNotFound_WhenMerchantDoesNotExist()
    {
        // Arrange
        var merchantId = Guid.NewGuid();
        _merchantRepositoryMock.Setup(x => x.GetByIdAsync(merchantId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Merchant?)null);

        var command = new UpdateSplitRulesCommand(merchantId, new UpdateSplitRulesRequest());

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorCode.Should().Be(ErrorCodes.MerchantNotFound);
    }

    [Fact]
    public async Task Handle_ShouldUpdateSplitRules_WhenRequestIsValid()
    {
        // Arrange
        var merchantId = Guid.NewGuid();
        var merchant = new Merchant(
            "Test Merch", 
            "111", 
            "123", 
            "test@test.com", 
            "555", 
            new AddressInfo("City", "Dist", "Country", "Zip", "Addr"), 
            false, 
            "http://url", 
            "{}"
        );
        
        _merchantRepositoryMock.Setup(x => x.GetByIdAsync(merchantId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(merchant);

        var rules = new List<SplitRuleDto>
        {
            new SplitRuleDto { Type = (int)SplitRuleType.Fixed, FixedAmount = 5.0m, ReceiverRole = "Platform" },
            new SplitRuleDto { Type = (int)SplitRuleType.Percentage, Percentage = 10.0m, ReceiverRole = "Marketplace" }
        };

        var command = new UpdateSplitRulesCommand(merchantId, new UpdateSplitRulesRequest { Rules = rules });

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        
        merchant.SplitRules.Should().HaveCount(2);
        merchant.SplitRules.Should().Contain(r => r.Type == SplitRuleType.Fixed && r.FixedAmount == 5.0m);
        merchant.SplitRules.Should().Contain(r => r.Type == SplitRuleType.Percentage && r.Percentage == 10.0m);
        
        _merchantRepositoryMock.Verify(x => x.Update(merchant), Times.Once);
        _dbContextMock.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }
}

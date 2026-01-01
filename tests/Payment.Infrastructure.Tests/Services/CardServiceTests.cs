using System;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using Payment.Application.Interfaces;
using Payment.Contract.Common;
using Payment.Domain.Entities;
using Payment.Domain.Enums;
using Payment.Domain.Interfaces;
using Payment.Infrastructure.Services;
using Xunit;

namespace Payment.Infrastructure.Tests.Services;

public class CardServiceTests
{
    private readonly Mock<IBinService> _binServiceMock;
    private readonly Mock<IRepository<Card>> _cardRepositoryMock;
    private readonly Mock<IAppDbContext> _dbContextMock;
    private readonly CardService _sut;

    public CardServiceTests()
    {
        _binServiceMock = new Mock<IBinService>();
        _cardRepositoryMock = new Mock<IRepository<Card>>();
        _dbContextMock = new Mock<IAppDbContext>();
        _sut = new CardService(_binServiceMock.Object, _cardRepositoryMock.Object, _dbContextMock.Object);
    }

    [Fact]
    public async Task CreateCardInstanceAsync_ShouldReturnCard_WithoutSaving()
    {
        // Arrange
        var pan = "4111111111111111";
        var holderName = "John Doe";
        short expMonth = 12;
        short expYear = 2025;

        _binServiceMock.Setup(x => x.GetBinInfoAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<BinDto>.Success(new BinDto
            {
                BinCode = "411111",
                CardBrand = "Bonus",
                CardType = "Credit",
                BankName = "Garanti"
            }));

        // Act
        var result = await _sut.CreateCardInstanceAsync(pan, holderName, expMonth, expYear);

        // Assert
        result.Should().NotBeNull();
        result.Last4.Should().Be("1111");
        result.BinNumber.Should().Be(411111);
        result.CardBrand.Should().Be(CardBrand.Bonus);
        result.HolderName.Should().Be(holderName);
        
        // Verify that repository was NOT called
        _cardRepositoryMock.Verify(x => x.AddAsync(It.IsAny<Card>(), It.IsAny<CancellationToken>()), Times.Never);
        _dbContextMock.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task SaveCardAsync_ShouldSaveCard()
    {
        // Arrange
        var card = new Card("token", "1111", 411111);

        // Act
        await _sut.SaveCardAsync(card);

        // Assert
        _cardRepositoryMock.Verify(x => x.AddAsync(card, It.IsAny<CancellationToken>()), Times.Once);
        _dbContextMock.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }
}

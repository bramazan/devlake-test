using FluentAssertions;
using MockQueryable.Moq;
using Moq;
using Payment.Application.Features.Transactions.Queries;
using Payment.Application.Interfaces;
using Payment.Domain.Entities;
using Payment.Domain.Enums;
using Xunit;

namespace Payment.Application.Tests.Features.Transactions.Queries;

public class GetTransactionsQueryTests
{
    private readonly Mock<IAppDbContext> _dbContextMock;
    private readonly GetTransactionsQueryHandler _handler;

    public GetTransactionsQueryTests()
    {
        _dbContextMock = new Mock<IAppDbContext>();
        _handler = new GetTransactionsQueryHandler(_dbContextMock.Object);
    }

    [Fact]
    public async Task Handle_ShouldReturnPaginatedTransactions_WhenNoFiltersApplied()
    {
        // Arrange
        var merchantId = Guid.NewGuid();
        var transactions = new List<Transaction>
        {
            new Transaction { Id = Guid.NewGuid(), MerchantId = merchantId, Amount = 100, CreatedAt = DateTime.UtcNow.AddMinutes(-1), Merchant = new Merchant { Name = "Merchant 1" } },
            new Transaction { Id = Guid.NewGuid(), MerchantId = merchantId, Amount = 200, CreatedAt = DateTime.UtcNow.AddMinutes(-2), Merchant = new Merchant { Name = "Merchant 1" } },
            new Transaction { Id = Guid.NewGuid(), MerchantId = merchantId, Amount = 300, CreatedAt = DateTime.UtcNow.AddMinutes(-3), Merchant = new Merchant { Name = "Merchant 1" } }
        };

        var mockDbSet = transactions.AsQueryable().BuildMockDbSet();
        _dbContextMock.Setup(x => x.Transactions).Returns(mockDbSet.Object);

        var query = new GetTransactionsQuery { Page = 1, PageSize = 2 };

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Data.Items.Should().HaveCount(2);
        result.Data.TotalCount.Should().Be(3);
        result.Data.TotalPages.Should().Be(2);
        
        // Sorting check (Default Descending)
        result.Data.Items[0].Amount.Should().Be(100); // Created -1 min (Latest)
        result.Data.Items[1].Amount.Should().Be(200); // Created -2 min
    }

    [Fact]
    public async Task Handle_ShouldFilterByStatus_WhenStatusProvided()
    {
        // Arrange
        var merchantId = Guid.NewGuid();
        var transactions = new List<Transaction>
        {
            new Transaction { Id = Guid.NewGuid(), MerchantId = merchantId, Status = TransactionStatus.Completed, Merchant = new Merchant { Name = "M1" } },
            new Transaction { Id = Guid.NewGuid(), MerchantId = merchantId, Status = TransactionStatus.Failed, Merchant = new Merchant { Name = "M1" } }
        };

        var mockDbSet = transactions.AsQueryable().BuildMockDbSet();
        _dbContextMock.Setup(x => x.Transactions).Returns(mockDbSet.Object);

        var query = new GetTransactionsQuery { Status = TransactionStatus.Completed };

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Data.Items.Should().HaveCount(1);
        result.Data.Items[0].Status.Should().Be(TransactionStatus.Completed);
    }

    [Fact]
    public async Task Handle_ShouldFilterByDateRange_WhenDatesProvided()
    {
        // Arrange
        var merchantId = Guid.NewGuid();
        var now = DateTime.UtcNow;
        var transactions = new List<Transaction>
        {
            new Transaction { Id = Guid.NewGuid(), CreatedAt = now.AddDays(-5), Merchant = new Merchant { Name = "M1" } },
            new Transaction { Id = Guid.NewGuid(), CreatedAt = now.AddDays(-2), Merchant = new Merchant { Name = "M1" } }, // Target
            new Transaction { Id = Guid.NewGuid(), CreatedAt = now, Merchant = new Merchant { Name = "M1" } }
        };

        var mockDbSet = transactions.AsQueryable().BuildMockDbSet();
        _dbContextMock.Setup(x => x.Transactions).Returns(mockDbSet.Object);

        var query = new GetTransactionsQuery 
        { 
            StartDate = now.AddDays(-3),
            EndDate = now.AddDays(-1)
        };

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Data.Items.Should().HaveCount(1);
        result.Data.Items[0].CreatedAt.Should().BeCloseTo(now.AddDays(-2), TimeSpan.FromSeconds(1));
    }
}

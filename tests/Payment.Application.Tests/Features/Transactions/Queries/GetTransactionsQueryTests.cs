using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Payment.Application.Features.Transactions.Queries;
using Payment.Application.Interfaces;
using Payment.Domain.Entities;
using Payment.Domain.Enums;
using Payment.Domain.ValueObjects;
using Payment.Infrastructure.Persistence;
using Xunit;

namespace Payment.Application.Tests.Features.Transactions.Queries;

public class GetTransactionsQueryTests : IDisposable
{
    private readonly ApplicationDbContext _dbContext;
    private readonly GetTransactionsQueryHandler _handler;

    public GetTransactionsQueryTests()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;
        
        _dbContext = new ApplicationDbContext(options);
        _handler = new GetTransactionsQueryHandler(_dbContext);
    }

    public void Dispose()
    {
        _dbContext.Database.EnsureDeleted();
        _dbContext.Dispose();
    }

    [Fact]
    public async Task Handle_ShouldReturnPaginatedTransactions_WhenNoFiltersApplied()
    {
        // Arrange
        var merchant = new Merchant(
            "Merchant 1", 
            "TAX1", 
            "1111", 
            "m1@test.com", 
            "123456", 
            new AddressInfo("City", "District", "Line", "TUR", "12345"), 
            false);
        merchant.Id = Guid.NewGuid();
        
        _dbContext.Merchants.Add(merchant);
        await _dbContext.SaveChangesAsync();

        var config = new ConnectorConfiguration(Guid.NewGuid(), 1, "Test", "test", "http://test", null, null, null, null, null, true);
        config.Id = Guid.NewGuid();
        _dbContext.ConnectorConfigurations.Add(config);
        await _dbContext.SaveChangesAsync();

        var transactions = new List<Transaction>
        {
            new Transaction(merchant.Id, config.ConfigurationId, "ORD1", 100, "TRY", OperationType.Sale, PaymentType.Non3D, PaymentMethod.CreditCard) 
            { 
                Id = Guid.NewGuid(), 
                CreatedAt = DateTime.UtcNow.AddMinutes(-1),
                Merchant = merchant,
                ConnectorConfig = config,
                MaskedCardNumber = "411111XXXXXX1111",
                CardBrand = "Visa",
                CardHolderName = "Test User"
            },
            new Transaction(merchant.Id, config.ConfigurationId, "ORD2", 200, "TRY", OperationType.Sale, PaymentType.Non3D, PaymentMethod.CreditCard) 
            { 
                Id = Guid.NewGuid(), 
                CreatedAt = DateTime.UtcNow.AddMinutes(-2),
                Merchant = merchant,
                ConnectorConfig = config,
                MaskedCardNumber = "411111XXXXXX1111",
                CardBrand = "Visa",
                CardHolderName = "Test User"
            },
            new Transaction(merchant.Id, config.ConfigurationId, "ORD3", 300, "TRY", OperationType.Sale, PaymentType.Non3D, PaymentMethod.CreditCard) 
            { 
                Id = Guid.NewGuid(), 
                CreatedAt = DateTime.UtcNow.AddMinutes(-3),
                Merchant = merchant,
                ConnectorConfig = config,
                MaskedCardNumber = "411111XXXXXX1111",
                CardBrand = "Visa",
                CardHolderName = "Test User"
            }
        };

        _dbContext.Transactions.AddRange(transactions);
        await _dbContext.SaveChangesAsync();

        var query = new GetTransactionsQuery { Page = 1, PageSize = 2 };

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Data!.Items.Should().HaveCount(2);
        result.Data!.TotalCount.Should().Be(3);
        result.Data!.TotalPages.Should().Be(2);
        
        // Sorting check (Default Descending)
        result.Data!.Items[0].Amount.Should().Be(100); // Created -1 min (Latest)
        result.Data!.Items[1].Amount.Should().Be(200); // Created -2 min
    }

    [Fact]
    public async Task Handle_ShouldFilterByStatus_WhenStatusProvided()
    {
        // Arrange
        var merchant = new Merchant(
            "Merchant 1", 
            "TAX2", 
            "1111", 
            "m2@test.com", 
            "123456", 
            new AddressInfo("City", "District", "Line", "TUR", "12345"), 
            false);
        merchant.Id = Guid.NewGuid();

        _dbContext.Merchants.Add(merchant);
        await _dbContext.SaveChangesAsync();

        var config = new ConnectorConfiguration(Guid.NewGuid(), 1, "Test", "test", "http://test", null, null, null, null, null, true);
        config.Id = Guid.NewGuid();
        _dbContext.ConnectorConfigurations.Add(config);
        await _dbContext.SaveChangesAsync();

        var t1 = new Transaction(merchant.Id, config.ConfigurationId, "ORD4", 100, "TRY", OperationType.Sale, PaymentType.Non3D, PaymentMethod.CreditCard)
        {
            Id = Guid.NewGuid(),
            Status = TransactionStatus.Completed,
            Merchant = merchant,
            ConnectorConfig = config,
            MaskedCardNumber = "411111XXXXXX1111",
            CardBrand = "Visa",
            CardHolderName = "Test User"
        };
        var t2 = new Transaction(merchant.Id, config.ConfigurationId, "ORD5", 100, "TRY", OperationType.Sale, PaymentType.Non3D, PaymentMethod.CreditCard)
        {
            Id = Guid.NewGuid(),
            Status = TransactionStatus.Failed,
            Merchant = merchant,
            ConnectorConfig = config,
            MaskedCardNumber = "411111XXXXXX1111",
            CardBrand = "Visa",
            CardHolderName = "Test User"
        };

        _dbContext.Transactions.AddRange(new[] { t1, t2 });
        await _dbContext.SaveChangesAsync();

        var query = new GetTransactionsQuery { Status = TransactionStatus.Completed };

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Data!.Items.Should().HaveCount(1);
        result.Data!.Items[0].Status.Should().Be(TransactionStatus.Completed);
    }

    [Fact]
    public async Task Handle_ShouldFilterByDateRange_WhenDatesProvided()
    {
        // Arrange
        var merchant = new Merchant(
            "Merchant 1", 
            "TAX3", 
            "1111", 
            "m3@test.com", 
            "123456", 
            new AddressInfo("City", "District", "Line", "TUR", "12345"), 
            false);
        merchant.Id = Guid.NewGuid();

        _dbContext.Merchants.Add(merchant);
        await _dbContext.SaveChangesAsync();

        var config = new ConnectorConfiguration(Guid.NewGuid(), 1, "Test", "test", "http://test", null, null, null, null, null, true);
        config.Id = Guid.NewGuid();
        _dbContext.ConnectorConfigurations.Add(config);
        await _dbContext.SaveChangesAsync();

        var now = DateTime.UtcNow;
        var t1 = new Transaction(merchant.Id, config.ConfigurationId, "ORD6", 100, "TRY", OperationType.Sale, PaymentType.Non3D, PaymentMethod.CreditCard)
        {
            Id = Guid.NewGuid(),
            CreatedAt = now.AddDays(-5),
            Merchant = merchant,
            ConnectorConfig = config,
            MaskedCardNumber = "411111XXXXXX1111",
            CardBrand = "Visa",
            CardHolderName = "Test User"
        };
        var t2 = new Transaction(merchant.Id, config.ConfigurationId, "ORD7", 100, "TRY", OperationType.Sale, PaymentType.Non3D, PaymentMethod.CreditCard)
        {
            Id = Guid.NewGuid(),
            CreatedAt = now.AddDays(-2),
            Merchant = merchant,
            ConnectorConfig = config,
            MaskedCardNumber = "411111XXXXXX1111",
            CardBrand = "Visa",
            CardHolderName = "Test User"
        };
        var t3 = new Transaction(merchant.Id, config.ConfigurationId, "ORD8", 100, "TRY", OperationType.Sale, PaymentType.Non3D, PaymentMethod.CreditCard)
        {
            Id = Guid.NewGuid(),
            CreatedAt = now,
            Merchant = merchant,
            ConnectorConfig = config,
            MaskedCardNumber = "411111XXXXXX1111",
            CardBrand = "Visa",
            CardHolderName = "Test User"
        };

        _dbContext.Transactions.AddRange(new[] { t1, t2, t3 });
        await _dbContext.SaveChangesAsync();

        var query = new GetTransactionsQuery 
        { 
            StartDate = now.AddDays(-3),
            EndDate = now.AddDays(-1)
        };

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Data!.Items.Should().HaveCount(1);
        result.Data!.Items[0].CreatedAt.Should().BeCloseTo(now.AddDays(-2), TimeSpan.FromSeconds(1));
    }
}

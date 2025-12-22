using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Payment.Application.Features.Transactions.Queries;
using Payment.Application.Interfaces;
using Payment.Domain.Entities;
using Payment.Domain.Enums;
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
    
    private Merchant CreateTestMerchant(string taxId)
    {
        var merchant = new Merchant("Test Merchant", taxId, false);
        merchant.Id = Guid.NewGuid();
        return merchant;
    }
    
    private ConnectorConfiguration CreateTestConfig()
    {
        var config = new ConnectorConfiguration(Guid.NewGuid(), 1, "Test", "test", "http://test", null, null, null, null, null, true);
        config.Id = Guid.NewGuid();
        return config;
    }
    
    private Transaction CreateTestTransaction(Guid merchantId, Guid configId, string orderId, decimal amount, Merchant merchant, ConnectorConfiguration config)
    {
        return new Transaction(merchantId, configId, orderId, amount, "TRY", OperationType.Sale, PaymentType.Card, 1, false)
        {
            Id = Guid.NewGuid(),
            Merchant = merchant,
            ConnectorConfig = config,
            MaskedCardNumber = "411111XXXXXX1111",
            CardBrand = "Visa",
            CardHolderName = "Test User"
        };
    }

    [Fact]
    public async Task Handle_ShouldReturnPaginatedTransactions_WhenNoFiltersApplied()
    {
        // Arrange
        var merchant = CreateTestMerchant("TAX1");
        _dbContext.Merchants.Add(merchant);
        await _dbContext.SaveChangesAsync();

        var config = CreateTestConfig();
        _dbContext.ConnectorConfigurations.Add(config);
        await _dbContext.SaveChangesAsync();

        var transactions = new List<Transaction>
        {
            CreateTestTransaction(merchant.Id, config.ConfigurationId, "ORD1", 100, merchant, config),
            CreateTestTransaction(merchant.Id, config.ConfigurationId, "ORD2", 200, merchant, config),
            CreateTestTransaction(merchant.Id, config.ConfigurationId, "ORD3", 300, merchant, config)
        };
        
        transactions[0].CreatedAt = DateTime.UtcNow.AddMinutes(-1);
        transactions[1].CreatedAt = DateTime.UtcNow.AddMinutes(-2);
        transactions[2].CreatedAt = DateTime.UtcNow.AddMinutes(-3);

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
        var merchant = CreateTestMerchant("TAX2");
        _dbContext.Merchants.Add(merchant);
        await _dbContext.SaveChangesAsync();

        var config = CreateTestConfig();
        _dbContext.ConnectorConfigurations.Add(config);
        await _dbContext.SaveChangesAsync();

        var t1 = CreateTestTransaction(merchant.Id, config.ConfigurationId, "ORD4", 100, merchant, config);
        t1.Status = TransactionStatus.Completed;
        
        var t2 = CreateTestTransaction(merchant.Id, config.ConfigurationId, "ORD5", 100, merchant, config);
        t2.Status = TransactionStatus.Failed;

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
        var merchant = CreateTestMerchant("TAX3");
        _dbContext.Merchants.Add(merchant);
        await _dbContext.SaveChangesAsync();

        var config = CreateTestConfig();
        _dbContext.ConnectorConfigurations.Add(config);
        await _dbContext.SaveChangesAsync();

        var now = DateTime.UtcNow;
        
        var t1 = CreateTestTransaction(merchant.Id, config.ConfigurationId, "ORD6", 100, merchant, config);
        t1.CreatedAt = now.AddDays(-5);
        
        var t2 = CreateTestTransaction(merchant.Id, config.ConfigurationId, "ORD7", 100, merchant, config);
        t2.CreatedAt = now.AddDays(-2);
        
        var t3 = CreateTestTransaction(merchant.Id, config.ConfigurationId, "ORD8", 100, merchant, config);
        t3.CreatedAt = now;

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

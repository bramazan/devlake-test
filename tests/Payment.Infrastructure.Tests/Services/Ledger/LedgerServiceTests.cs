using Moq;
using Payment.Domain.Entities;
using Payment.Domain.Interfaces;
using Payment.Infrastructure.Services.Ledger;
using Microsoft.Extensions.Logging;
using Payment.Domain.Common;
using Xunit;
using Payment.Application.Interfaces;
using Payment.Domain.Enums;

namespace Payment.Infrastructure.Tests.Services.Ledger;

public class LedgerServiceTests
{
    private readonly Mock<ILedgerClient> _ledgerClientMock;
    private readonly Mock<IRepository<Transaction>> _transactionRepositoryMock;
    private readonly Mock<IAppDbContext> _dbContextMock;
    private readonly Mock<ILogger<LedgerService>> _loggerMock;
    private readonly LedgerService _ledgerService;

    public LedgerServiceTests()
    {
        _ledgerClientMock = new Mock<ILedgerClient>();
        _transactionRepositoryMock = new Mock<IRepository<Transaction>>();
        _dbContextMock = new Mock<IAppDbContext>();
        _loggerMock = new Mock<ILogger<LedgerService>>();
        
        _ledgerService = new LedgerService(
            _ledgerClientMock.Object,
            _transactionRepositoryMock.Object,
            _dbContextMock.Object,
            _loggerMock.Object);
    }

    [Fact]
    public async Task RecordPaymentAsync_Should_Update_Transaction_With_LedgerId_On_Success()
    {
        // Arrange
        var transactionId = Guid.NewGuid();
        var amount = 100.00m;
        var currency = "TRY";
        var ledgerTxId = "L-12345";
        
        var transaction = new Transaction(
            Guid.NewGuid(),
            Guid.NewGuid(),
            "ORDER-123",
            100,
            "TRY",
            OperationType.Sale,
            PaymentType.Non3D,
            PaymentMethod.CreditCard,
            1,
            null,
            null,
            null,
            "411111******1111",
            "Visa",
            "John Doe"
        );
        _transactionRepositoryMock.Setup(r => r.GetByIdAsync(transactionId, default))
            .ReturnsAsync(transaction);
            
        _ledgerClientMock.Setup(c => c.CreateTransactionAsync(It.IsAny<string>(), It.IsAny<object>()))
            .ReturnsAsync(Result<string>.Success(ledgerTxId));

        // Act
        var result = await _ledgerService.RecordPaymentAsync(transactionId, amount, currency);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal(ledgerTxId, result.Data);
        Assert.Equal(ledgerTxId, transaction.LedgerTransactionId);
        
        _transactionRepositoryMock.Verify(r => r.Update(transaction), Times.Once);
        _dbContextMock.Verify(r => r.SaveChangesAsync(default), Times.Once);
    }

    [Fact]
    public async Task RecordRefundAsync_Should_Call_LedgerClient_With_Refund_Type()
    {
        // Arrange
        var transactionId = Guid.NewGuid();
        var refundId = Guid.NewGuid();
        var amount = 50.00m;
        var currency = "TRY";
        var ledgerTxId = "L-REF-1";
        
        var transaction = new Transaction(
            Guid.NewGuid(),
            Guid.NewGuid(),
            "ORD-1",
            100.00m,
            currency,
            OperationType.Sale,
            PaymentType.Non3D,
            PaymentMethod.CreditCard,
            1,
            null,
            null,
            null,
            "411111******1111",
            "Visa",
            "John Doe"
        );

        _transactionRepositoryMock.Setup(r => r.GetByIdAsync(transactionId, default))
            .ReturnsAsync(transaction);
            
        _ledgerClientMock.Setup(c => c.CreateTransactionAsync(It.IsAny<string>(), It.IsAny<object>()))
            .ReturnsAsync(Result<string>.Success(ledgerTxId));

        // Act
        var result = await _ledgerService.RecordRefundAsync(transactionId, refundId, amount, currency);

        // Assert
        Assert.True(result.IsSuccess);
        _ledgerClientMock.Verify(c => c.CreateTransactionAsync("odeal", It.Is<object>(o => 
            o.ToString()!.Contains("REFUND"))), Times.Once);
    }
}

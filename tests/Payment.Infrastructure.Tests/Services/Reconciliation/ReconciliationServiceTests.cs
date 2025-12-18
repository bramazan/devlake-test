using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Moq;
using Payment.Domain.Common;
using Payment.Domain.Entities;
using Payment.Domain.Enums;
using Payment.Domain.Interfaces;
using Payment.Domain.Models;
using Payment.Infrastructure.Services.Reconciliation;
using Xunit;

namespace Payment.Infrastructure.Tests.Services.Reconciliation;

public class ReconciliationServiceTests
{
    private readonly Mock<ILedgerClient> _ledgerClientMock;
    private readonly Mock<IRepository<Transaction>> _transactionRepositoryMock;
    private readonly Mock<ILogger<ReconciliationService>> _loggerMock;
    private readonly ReconciliationOptions _options;
    private readonly ReconciliationService _reconciliationService;

    public ReconciliationServiceTests()
    {
        _ledgerClientMock = new Mock<ILedgerClient>();
        _transactionRepositoryMock = new Mock<IRepository<Transaction>>();
        _loggerMock = new Mock<ILogger<ReconciliationService>>();
        _options = new ReconciliationOptions
        {
            LedgerName = "odeal",
            BatchSize = 100,
            DefaultLookbackDays = 1
        };

        _reconciliationService = new ReconciliationService(
            _ledgerClientMock.Object,
            _transactionRepositoryMock.Object,
            Options.Create(_options),
            _loggerMock.Object);
    }

    [Fact]
    public async Task RunReconciliationAsync_Should_Match_Transactions_When_Amounts_Equal()
    {
        // Arrange
        var transactionId = Guid.NewGuid();
        var ledgerTxId = "L-12345";
        
        var transaction = CreateTransaction(transactionId, 100.00m, ledgerTxId);
        var ledgerTx = new LedgerTransactionSummary(
            TxId: ledgerTxId,
            AmountInCents: 10000, // 100.00 * 100
            Asset: "TRY",
            Metadata: new Dictionary<string, string> { { "transaction_id", transactionId.ToString() } },
            Timestamp: DateTime.UtcNow);

        SetupMocks(new[] { transaction }, new[] { ledgerTx });

        // Act
        var result = await _reconciliationService.RunReconciliationAsync(
            DateOnly.FromDateTime(DateTime.UtcNow.AddDays(-1)),
            DateOnly.FromDateTime(DateTime.UtcNow));

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal(1, result.Data!.MatchedCount);
        Assert.Equal(0, result.Data.MismatchCount);
        Assert.Equal(0, result.Data.OrphanDbCount);
        Assert.Equal(0, result.Data.OrphanLedgerCount);
        Assert.True(result.Data.IsSuccessful);
    }

    [Fact]
    public async Task RunReconciliationAsync_Should_Detect_Amount_Mismatch()
    {
        // Arrange
        var transactionId = Guid.NewGuid();
        var ledgerTxId = "L-12345";
        
        var transaction = CreateTransaction(transactionId, 100.00m, ledgerTxId);
        var ledgerTx = new LedgerTransactionSummary(
            TxId: ledgerTxId,
            AmountInCents: 9900, // 99.00 * 100 - MISMATCH
            Asset: "TRY",
            Metadata: new Dictionary<string, string> { { "transaction_id", transactionId.ToString() } },
            Timestamp: DateTime.UtcNow);

        SetupMocks(new[] { transaction }, new[] { ledgerTx });

        // Act
        var result = await _reconciliationService.RunReconciliationAsync(
            DateOnly.FromDateTime(DateTime.UtcNow.AddDays(-1)),
            DateOnly.FromDateTime(DateTime.UtcNow));

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal(0, result.Data!.MatchedCount);
        Assert.Equal(1, result.Data.MismatchCount);
        Assert.False(result.Data.IsSuccessful);
        
        var discrepancy = result.Data.Discrepancies.First();
        Assert.Equal(ReconciliationStatus.AMOUNT_MISMATCH, discrepancy.Status);
        Assert.Equal(100.00m, discrepancy.DbAmount);
        Assert.Equal(99.00m, discrepancy.LedgerAmount);
        Assert.Equal(1.00m, discrepancy.Difference);
    }

    [Fact]
    public async Task RunReconciliationAsync_Should_Detect_Orphan_DB_Transaction()
    {
        // Arrange
        var transactionId = Guid.NewGuid();
        var ledgerTxId = "L-12345";
        
        var transaction = CreateTransaction(transactionId, 100.00m, ledgerTxId);

        // No ledger transactions
        SetupMocks(new[] { transaction }, Array.Empty<LedgerTransactionSummary>());

        // Act
        var result = await _reconciliationService.RunReconciliationAsync(
            DateOnly.FromDateTime(DateTime.UtcNow.AddDays(-1)),
            DateOnly.FromDateTime(DateTime.UtcNow));

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal(1, result.Data!.OrphanDbCount);
        Assert.False(result.Data.IsSuccessful);
        
        var discrepancy = result.Data.Discrepancies.First();
        Assert.Equal(ReconciliationStatus.ORPHAN_DB, discrepancy.Status);
    }

    [Fact]
    public async Task RunReconciliationAsync_Should_Detect_Orphan_Ledger_Transaction()
    {
        // Arrange
        var ledgerTxId = "L-12345";
        
        var ledgerTx = new LedgerTransactionSummary(
            TxId: ledgerTxId,
            AmountInCents: 10000,
            Asset: "TRY",
            Metadata: new Dictionary<string, string>(),
            Timestamp: DateTime.UtcNow);

        // No DB transactions
        SetupMocks(Array.Empty<Transaction>(), new[] { ledgerTx });

        // Act
        var result = await _reconciliationService.RunReconciliationAsync(
            DateOnly.FromDateTime(DateTime.UtcNow.AddDays(-1)),
            DateOnly.FromDateTime(DateTime.UtcNow));

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal(1, result.Data!.OrphanLedgerCount);
        Assert.False(result.Data.IsSuccessful);
        
        var discrepancy = result.Data.Discrepancies.First();
        Assert.Equal(ReconciliationStatus.ORPHAN_LEDGER, discrepancy.Status);
    }

    [Fact]
    public async Task RunReconciliationAsync_Should_Mark_PendingSync_When_No_LedgerTransactionId()
    {
        // Arrange
        var transactionId = Guid.NewGuid();
        
        var transaction = CreateTransaction(transactionId, 100.00m, ledgerTxId: null);

        SetupMocks(new[] { transaction }, Array.Empty<LedgerTransactionSummary>());

        // Act
        var result = await _reconciliationService.RunReconciliationAsync(
            DateOnly.FromDateTime(DateTime.UtcNow.AddDays(-1)),
            DateOnly.FromDateTime(DateTime.UtcNow));

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal(1, result.Data!.PendingSyncCount);
        
        var discrepancy = result.Data.Discrepancies.First();
        Assert.Equal(ReconciliationStatus.PENDING_SYNC, discrepancy.Status);
    }

    private Transaction CreateTransaction(Guid id, decimal amount, string? ledgerTxId)
    {
        var transaction = new Transaction(
            Guid.NewGuid(), // merchantId
            Guid.NewGuid(), // customerId
            "ORD-1", // orderId
            amount, // amount
            "TRY", // currency
            OperationType.Sale, // operationType
            PaymentType.Non3D, // paymentType
            PaymentMethod.CreditCard, // paymentMethod
            1, // installmentCount
            null, // cardType
            null, // cardAssociation
            null, // cardBank
            "411111******1111", // maskedCardNumber
            "Visa", // cardBrand
            "John Doe" // cardHolderName
        );

        // Use reflection to set private properties for testing
        var idProperty = typeof(BaseEntity).GetProperty("Id");
        idProperty?.SetValue(transaction, id);

        var createdAtProperty = typeof(BaseEntity).GetProperty("CreatedAt");
        createdAtProperty?.SetValue(transaction, DateTime.UtcNow.AddHours(-1));

        if (!string.IsNullOrEmpty(ledgerTxId))
        {
            transaction.SetLedgerTransactionId(ledgerTxId);
        }

        transaction.MarkAsCompleted(amount);
        
        return transaction;
    }

    private void SetupMocks(IEnumerable<Transaction> dbTransactions, IEnumerable<LedgerTransactionSummary> ledgerTransactions)
    {
        _transactionRepositoryMock
            .Setup(r => r.GetAllAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(dbTransactions.ToList());

        _ledgerClientMock
            .Setup(c => c.GetTransactionsAsync(
                It.IsAny<string>(),
                It.IsAny<DateOnly>(),
                It.IsAny<DateOnly>(),
                It.IsAny<int>(),
                It.IsAny<string?>()))
            .ReturnsAsync(Result<List<LedgerTransactionSummary>>.Success(ledgerTransactions.ToList()));
    }
}

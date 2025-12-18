using Moq;
using Microsoft.EntityFrameworkCore;
using Payment.Application.Interfaces;
using Payment.Domain.Entities;
using Payment.Domain.Enums;
using Payment.Infrastructure.Persistence;
using Payment.Infrastructure.Services;
using Xunit;
using System.Reflection;

namespace Payment.Infrastructure.Tests.Services;

public class DisputeServiceTests
{
    private readonly ApplicationDbContext _context;
    private readonly Mock<IFileStorageService> _mockFileStorage;
    private readonly DisputeService _sut;

    public DisputeServiceTests()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;
        _context = new ApplicationDbContext(options);

        _mockFileStorage = new Mock<IFileStorageService>();
        _sut = new DisputeService(_context, _mockFileStorage.Object);
    }

    [Fact]
    public async Task CreateDisputeAsync_ShouldCreateDispute_WhenTransactionExists()
    {
        // Arrange
        var merchantId = Guid.NewGuid();
        var connectorConfigId = Guid.NewGuid();
        var transaction = new Transaction(
            merchantId, 
            connectorConfigId, 
            "ORDER-123", 
            100.00m, 
            "TRY", 
            OperationType.Sale, 
            PaymentType.Non3D, 
            PaymentMethod.CreditCard,
            1
        );
        _context.Transactions.Add(transaction);
        await _context.SaveChangesAsync();
        
        var transactionId = transaction.Id;

        // Act
        var dispute = await _sut.CreateDisputeAsync(transactionId, "Fraud", 100, DateTime.UtcNow.AddDays(7));

        // Assert
        Assert.NotNull(dispute);
        Assert.Equal(transactionId, dispute.TransactionId);
        Assert.Equal(DisputeStatus.Open, dispute.Status);
        
        var savedDispute = await _context.Disputes.FindAsync(dispute.Id);
        Assert.NotNull(savedDispute);
    }

    [Fact]
    public async Task UploadEvidenceAsync_ShouldUpdateDisputeWithFilePath()
    {
        // Arrange
        // Create Transaction first
        var transaction = new Transaction(
            Guid.NewGuid(), 
            Guid.NewGuid(), 
            "ORDER-456", 
            50.00m, 
            "TRY", 
            OperationType.Sale, 
            PaymentType.Non3D, 
            PaymentMethod.CreditCard,
            1
        );
        _context.Transactions.Add(transaction);
        await _context.SaveChangesAsync();

        var dispute = new Dispute
        {
            TransactionId = transaction.Id,
            Amount = 50.00m,
            Currency = "TRY",
            Reason = "Product not received",
            Status = DisputeStatus.Open
        };
        
        _context.Disputes.Add(dispute);
        await _context.SaveChangesAsync();

        var disputeId = dispute.Id;

        _mockFileStorage.Setup(fs => fs.UploadFileAsync(It.IsAny<Stream>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync("/path/to/file.pdf");

        // Verify it exists
        var exists = await _context.Disputes.AnyAsync(d => d.Id == disputeId);
        Assert.True(exists, "Dispute should exist in DB");

        // Act
        await _sut.UploadEvidenceAsync(disputeId, new MemoryStream(), "file.pdf", "application/pdf");

        // Assert
        var updatedDispute = await _context.Disputes.FindAsync(disputeId);
        Assert.NotNull(updatedDispute);
        Assert.Equal("/path/to/file.pdf", updatedDispute.EvidenceFilePath);
        Assert.NotNull(updatedDispute.EvidenceSubmittedAt);
    }
}

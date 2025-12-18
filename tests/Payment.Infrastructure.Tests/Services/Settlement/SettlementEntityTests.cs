using Payment.Domain.Entities;
using Payment.Domain.Enums;
using Xunit;

namespace Payment.Infrastructure.Tests.Services.Settlement;

/// <summary>
/// Unit tests for Settlement and SettlementItem entities.
/// </summary>
public class SettlementEntityTests
{
    [Fact]
    public void Settlement_AddItem_Sale_UpdatesTotals()
    {
        // Arrange
        var settlement = new Domain.Entities.Settlement(
            Guid.NewGuid(),
            new DateOnly(2025, 12, 1),
            new DateOnly(2025, 12, 1),
            new DateOnly(2025, 12, 2),
            "TRY");

        var item = SettlementItem.CreateSale(
            settlement.Id,
            Guid.NewGuid(),
            new DateOnly(2025, 12, 1),
            1000m,
            2.5m,
            0m);

        // Act
        settlement.AddItem(item);

        // Assert
        Assert.Equal(1, settlement.TotalTransactions);
        Assert.Equal(0, settlement.TotalRefunds);
        Assert.Equal(1000m, settlement.GrossAmount);
        Assert.Equal(25m, settlement.TotalCommission); // 1000 * 2.5%
        Assert.Equal(975m, settlement.NetAmount); // 1000 - 25
    }

    [Fact]
    public void Settlement_AddItem_Refund_ReducesGross()
    {
        // Arrange
        var settlement = new Domain.Entities.Settlement(
            Guid.NewGuid(),
            new DateOnly(2025, 12, 1),
            new DateOnly(2025, 12, 1),
            new DateOnly(2025, 12, 2),
            "TRY");

        // Add a sale first
        var saleItem = SettlementItem.CreateSale(
            settlement.Id,
            Guid.NewGuid(),
            new DateOnly(2025, 12, 1),
            1000m,
            2.5m,
            0m);
        settlement.AddItem(saleItem);

        // Add a refund
        var refundItem = SettlementItem.CreateRefund(
            settlement.Id,
            Guid.NewGuid(),
            new DateOnly(2025, 12, 1),
            200m,
            2.5m,
            returnCommission: true);
        settlement.AddItem(refundItem);

        // Assert
        Assert.Equal(1, settlement.TotalTransactions);
        Assert.Equal(1, settlement.TotalRefunds);
        Assert.Equal(800m, settlement.GrossAmount); // 1000 - 200
        // Commission: 25 (sale) + 5 (refund returned) = 30
        Assert.Equal(30m, settlement.TotalCommission);
    }

    [Fact]
    public void SettlementItem_CreateSale_CalculatesCommission()
    {
        // Arrange & Act
        var item = SettlementItem.CreateSale(
            Guid.NewGuid(),
            Guid.NewGuid(),
            new DateOnly(2025, 12, 1),
            1000m,
            2.5m,
            1m); // 1 TL fixed fee

        // Assert
        Assert.Equal(SettlementItemType.Sale, item.ItemType);
        Assert.Equal(1000m, item.GrossAmount);
        Assert.Equal(2.5m, item.CommissionRate);
        Assert.Equal(25m, item.CommissionAmount); // 1000 * 2.5%
        Assert.Equal(1m, item.FixedFee);
        Assert.Equal(974m, item.NetAmount); // 1000 - 25 - 1
    }

    [Fact]
    public void SettlementItem_CreateRefund_WithReturnCommission_CalculatesCorrectly()
    {
        // Arrange & Act
        var item = SettlementItem.CreateRefund(
            Guid.NewGuid(),
            Guid.NewGuid(),
            new DateOnly(2025, 12, 1),
            100m,
            2.5m,
            returnCommission: true);

        // Assert
        Assert.Equal(SettlementItemType.Refund, item.ItemType);
        Assert.Equal(100m, item.GrossAmount);
        Assert.Equal(2.5m, item.CommissionAmount); // Commission returned
        Assert.Equal(97.5m, item.NetAmount); // 100 - 2.5
    }

    [Fact]
    public void Settlement_MarkAsCalculated_UpdatesStatus()
    {
        // Arrange
        var settlement = new Domain.Entities.Settlement(
            Guid.NewGuid(),
            new DateOnly(2025, 12, 1),
            new DateOnly(2025, 12, 1),
            new DateOnly(2025, 12, 2),
            "TRY");

        // Act
        settlement.MarkAsCalculated();

        // Assert
        Assert.Equal(SettlementStatus.Calculated, settlement.Status);
        Assert.True(settlement.CalculatedAt > DateTime.MinValue);
    }

    [Fact]
    public void Settlement_MarkAsExported_AfterCalculated_Succeeds()
    {
        // Arrange
        var settlement = new Domain.Entities.Settlement(
            Guid.NewGuid(),
            new DateOnly(2025, 12, 1),
            new DateOnly(2025, 12, 1),
            new DateOnly(2025, 12, 2),
            "TRY");
        settlement.MarkAsCalculated();

        // Act
        settlement.MarkAsExported();

        // Assert
        Assert.Equal(SettlementStatus.Exported, settlement.Status);
    }

    [Fact]
    public void Settlement_MarkAsExported_FromPending_ThrowsException()
    {
        // Arrange
        var settlement = new Domain.Entities.Settlement(
            Guid.NewGuid(),
            new DateOnly(2025, 12, 1),
            new DateOnly(2025, 12, 1),
            new DateOnly(2025, 12, 2),
            "TRY");

        // Act & Assert
        Assert.Throws<InvalidOperationException>(() => settlement.MarkAsExported());
    }
}

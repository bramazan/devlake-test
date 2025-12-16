using Payment.Domain.Common;
using Payment.Domain.Entities;
using Payment.Domain.Models;
using Payment.Domain.ValueObjects;
using Payment.Infrastructure.Connectors.Vakifbank;
using Payment.Infrastructure.Connectors.Vakifbank.Models;
using Xunit;

namespace Payment.Infrastructure.Tests.Connectors.Vakifbank;

public class VakifbankTransformerTests
{
    private readonly VakifbankTransformer _transformer;

    public VakifbankTransformerTests()
    {
        _transformer = new VakifbankTransformer();
    }

    [Fact]
    public void TransformRequest_ShouldMapPropertiesCorrectly()
    {
        // Arrange
        var request = new PaymentRequest
        {
            TransactionId = "TX-123",
            Card = new CardInfo { Number = "1234567890123456", ExpireYear = "2025", ExpireMonth = "12", Cvv = "123" },
            Amount = new Money(100.50m, "TRY"),
            Order = new OrderInfo { Id = "ORD-001" }
        };

        // Mock ConnectorConfiguration since it has private setters/constructor
        // Using reflection or constructor if available. Constructor is public.
        var config = new ConnectorConfiguration(
            Guid.NewGuid(), 1, "Vakif", "PROD", "http://api.vakif",
            new SecretValue("MERCHANT1"), // ClientId
            new SecretValue("PASS"),      // ClientSecret
            null,
            new SecretValue("TERM1"),     // StoreKey -> TerminalId
            null,
            true
        );

        // Act
        var result = _transformer.TransformRequest(request, config);

        // Assert
        Assert.Equal("MERCHANT1", result.MerchantId);
        Assert.Equal("PASS", result.Password);
        Assert.Equal("TERM1", result.TerminalNo);
        Assert.Equal("1234567890123456", result.Pan);
        Assert.Equal("2512", result.Expiry); // YYMM
        Assert.Equal("123", result.Cvv);
        Assert.Equal(100.50m, result.Amount);
        Assert.Equal("949", result.CurrencyCode);
        Assert.Equal("ORD-001", result.OrderId);
    }

    [Fact]
    public void TransformResponse_ShouldMapSuccessCorrectly()
    {
        // Arrange
        var response = new VakifbankResponse
        {
            ResultCode = "0000",
            ResultDetail = "Approved",
            AuthCode = "AUTH123",
            HostDate = "20231225 120000",
            TransactionId = "TRANS-1"
        };

        var originalRequest = new PaymentRequest 
        { 
            TransactionId = "TX-ORIG",
            Order = new OrderInfo { Id = "ORD-001" },
            Amount = new Money(100, "TRY")
        };

        // Act
        var result = _transformer.TransformResponse(response, originalRequest);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal("TX-ORIG", result.TransactionId);
        Assert.Equal("TRANS-1", result.ConnectorPaymentId);
        Assert.Equal("AUTH123", result.AuthCode);
        Assert.Null(result.Error);
    }

    [Fact]
    public void TransformResponse_ShouldMapFailureCorrectly()
    {
        // Arrange
        var response = new VakifbankResponse
        {
            ResultCode = "0051",
            ResultDetail = "Insufficient Funds",
            HostDate = "20231225 120000"
        };

        var originalRequest = new PaymentRequest 
        { 
            TransactionId = "TX-ORIG",
            Amount = new Money(100, "TRY")
        };

        // Act
        var result = _transformer.TransformResponse(response, originalRequest);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.NotNull(result.Error);
        Assert.Equal("0051", result.Error.Code);
        Assert.Equal("0051 - Insufficient Funds", result.Error.Message);
    }
}

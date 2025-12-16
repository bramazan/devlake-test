using Payment.Domain.Entities;
using Payment.Domain.Models;
using Payment.Domain.ValueObjects;
using Payment.Infrastructure.Connectors.Halkbank;
using Payment.Infrastructure.Connectors.Halkbank.Models;
using Xunit;

namespace Payment.Infrastructure.Tests.Connectors.Halkbank;

public class HalkbankTransformerTests
{
    private readonly HalkbankTransformer _transformer;

    public HalkbankTransformerTests()
    {
        _transformer = new HalkbankTransformer();
    }

    [Fact]
    public void TransformRequest_ShouldMapFieldsCorrectly()
    {
        // Arrange
        var request = new PaymentRequest
        {
            TransactionId = "txn-123",
            MerchantId = "merch-123",
            Amount = new Money(100.50m, "TRY"),
            Installment = 3,
            Card = new CardInfo 
            {
                Number = "4111111111111111", 
                ExpireMonth = "12", 
                ExpireYear = "25", 
                Cvv = "123", 
                HolderName = "John Doe"
            }
        };
        request.Metadata["SubMerchantKey"] = "sub-key";
        request.Metadata["SubMerchantType"] = "sub-type";

        var config = new ConnectorConfiguration(
            Guid.NewGuid(),
            1,
            "Test",
            "PROD",
            "https://test",
            new SecretValue("client-id"),
            new SecretValue("password"),
            null,
            null,
            null,
            true
        );

        // Act
        var result = _transformer.TransformRequest(request, config);

        // Assert
        Assert.Equal("1.0", result.Version);
        Assert.Equal("PROD", result.Mode);
        Assert.Equal("client-id", result.Auth.ClientId);
        Assert.Equal("password", result.Auth.Password);
        
        Assert.Equal("txn-123", result.Order.TransId);
        Assert.Equal("949", result.Order.Currency); // TRY -> 949
        Assert.Equal("100.50", result.Order.Amount);
        Assert.Equal("3", result.Order.Installment);
        Assert.Equal("sub-key", result.Order.SubMerchantKey);
        Assert.Equal("sub-type", result.Order.SubMerchantType);
        
        Assert.Equal("4111111111111111", result.Order.Card.Number);
        Assert.Equal("1225", result.Order.Card.Expiry);
        Assert.Equal("123", result.Order.Card.Cvv);
    }

    [Fact]
    public void TransformResponse_ShouldMapSuccessCorrectly()
    {
        // Arrange
        var halkbankResponse = new HalkbankResponse
        {
            ResponseCode = "00",
            ResponseMessage = "Approved",
            OrderId = "order-123",
            TransId = "trans-123",
            AuthCode = "auth-123",
            HostRefNum = "host-123"
        };
        
        var originalRequest = new PaymentRequest
        {
            TransactionId = "txn-123",
            Amount = new Money(100m, "TRY"),
            Card = new CardInfo 
            {
                Number = "411111", 
                ExpireMonth = "12", 
                ExpireYear = "25", 
                Cvv = "123", 
                HolderName = "John Doe"
            }
        };

        // Act
        var result = _transformer.TransformResponse(halkbankResponse, originalRequest);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal("order-123", result.PaymentId);
        Assert.Equal("trans-123", result.ConnectorPaymentId);
        Assert.Equal("auth-123", result.AuthCode);
        Assert.Equal("host-123", result.HostReference);
        Assert.Equal("Halkbank", result.Connector);
    }

    [Fact]
    public void TransformResponse_ShouldMapErrorCorrectly()
    {
        // Arrange
        var halkbankResponse = new HalkbankResponse
        {
            ResponseCode = "99",
            ResponseMessage = "General Error"
        };
        
        var originalRequest = new PaymentRequest
        {
            TransactionId = "txn-123",
            Amount = new Money(100m, "TRY")
        };

        // Act
        var result = _transformer.TransformResponse(halkbankResponse, originalRequest);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.NotNull(result.Error);
        Assert.Equal("99", result.Error.Code);
        Assert.Equal("General Error", result.Error.Message);
    }
}

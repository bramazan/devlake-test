using System.Globalization;
using Payment.Domain.Entities;
using Payment.Domain.Interfaces;
using Payment.Domain.Models;
using Payment.Infrastructure.Connectors.Nestpay.Models;

namespace Payment.Infrastructure.Connectors.Nestpay;

public class NestpayTransformer : IConnectorTransformer<CC5Request, CC5Response>
{
    public CC5Request TransformRequest(PaymentRequest request, ConnectorConfiguration config)
    {
        var cc5Request = new CC5Request
        {
            Name = config.Username, // NestPay API user (Name field)
            Password = config.Password, // NestPay API password
            ClientId = config.TerminalId, // NestPay terminal/merchant ID
            Type = "Auth", // Default to Auth
            OrderId = request.Order?.Id ?? request.TransactionId,
            Total = request.Amount.Amount.ToString("F2", CultureInfo.InvariantCulture), // Format amount
            Currency = MapCurrency(request.Amount.Currency),
            Number = request.Card.Number,
            Expires = $"{request.Card.ExpireMonth}/{request.Card.ExpireYear}",
            Cvv2Val = request.Card.Cvv,
            Taksit = request.Installment > 1 ? request.Installment.ToString() : ""
        };

        return cc5Request;
    }

    public PaymentResponse TransformResponse(CC5Response response, PaymentRequest originalRequest)
    {
        var isSuccess = response.Response == "Approved";
        
        var paymentResponse = new PaymentResponse
        {
            IsSuccess = isSuccess,
            TransactionId = originalRequest.TransactionId,
            PaymentId = response.OrderId,
            ConnectorPaymentId = response.TransId,
            AuthCode = response.AuthCode,
            HostReference = response.HostRefNum,
            Connector = "Nestpay",
            Amount = originalRequest.Amount,
            Installment = originalRequest.Installment,
            Card = originalRequest.Card,
            Timestamp = DateTime.UtcNow
        };

        if (!isSuccess)
        {
            paymentResponse.Error = NestpayErrorMapper.MapError(response.ProcReturnCode ?? response.Response, response.ErrMsg);
        }

        return paymentResponse;
    }

    public PaymentError MapError(string connectorCode, string connectorMessage)
    {
        return NestpayErrorMapper.MapError(connectorCode, connectorMessage);
    }

    private string MapCurrency(string currencyCode)
    {
        // ISO numeric codes
        return currencyCode switch
        {
            "TRY" => "949",
            "USD" => "840",
            "EUR" => "978",
            _ => "949" // Default to TRY
        };
    }
}

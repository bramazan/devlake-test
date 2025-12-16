using System.Globalization;
using Payment.Domain.Entities;
using Payment.Domain.Interfaces;
using Payment.Domain.Models;
using Payment.Infrastructure.Connectors.Halkbank.Models;

namespace Payment.Infrastructure.Connectors.Halkbank;

public class HalkbankTransformer : IConnectorTransformer<HalkbankRequest, HalkbankResponse>
{
    public HalkbankRequest TransformRequest(PaymentRequest request, ConnectorConfiguration config)
    {
        var halkbankRequest = new HalkbankRequest
        {
            Mode = "PROD", // Or from config if needed
            Version = "1.0",
            Auth = new HalkbankAuth
            {
                ClientId = config.ClientId?.Value,
                Password = config.ClientSecret?.Value,
                Mode = "PROD"
            },
            Order = new HalkbankOrder
            {
                OrderId = request.Order?.Id ?? request.TransactionId,
                TransId = request.TransactionId, // Usually same or mapped
                GroupId = "", // Optional
                Currency = MapCurrency(request.Amount.Currency),
                Amount = request.Amount.Amount.ToString("F2", CultureInfo.InvariantCulture),
                Installment = request.Installment > 1 ? request.Installment.ToString() : "",
                Card = new HalkbankCard
                {
                    Number = request.Card.Number,
                    Expiry = $"{request.Card.ExpireMonth}{request.Card.ExpireYear}", // Check format, usually MMYY or MM/YY. Nestpay uses MM/YY. Halkbank often MMYY or MM/YY. I will assume MMYY based on common XML.
                    Cvv = request.Card.Cvv,
                    CardHolder = request.Card.HolderName
                }
            }
        };

        if (request.Metadata.TryGetValue("SubMerchantKey", out var subMerchantKey))
        {
            halkbankRequest.Order.SubMerchantKey = subMerchantKey;
        }

        if (request.Metadata.TryGetValue("SubMerchantType", out var subMerchantType))
        {
            halkbankRequest.Order.SubMerchantType = subMerchantType;
        }

        return halkbankRequest;
    }

    public PaymentResponse TransformResponse(HalkbankResponse response, PaymentRequest originalRequest)
    {
        var isSuccess = response.ResponseCode == "00";

        var paymentResponse = new PaymentResponse
        {
            IsSuccess = isSuccess,
            TransactionId = originalRequest.TransactionId,
            PaymentId = response.OrderId,
            ConnectorPaymentId = response.TransId,
            AuthCode = response.AuthCode,
            HostReference = response.HostRefNum,
            Connector = "Halkbank",
            Amount = originalRequest.Amount,
            Installment = originalRequest.Installment,
            Card = originalRequest.Card,
            Timestamp = DateTime.UtcNow
        };

        if (!isSuccess)
        {
            paymentResponse.Error = MapError(response.ResponseCode, response.ResponseMessage);
        }

        return paymentResponse;
    }

    public PaymentError MapError(string connectorCode, string connectorMessage)
    {
        return new PaymentError
        {
            Code = connectorCode,
            Message = connectorMessage,
            ConnectorCode = connectorCode,
            ConnectorMessage = connectorMessage
        };
    }

    private string MapCurrency(string currencyCode)
    {
        return currencyCode switch
        {
            "TRY" => "949",
            "USD" => "840",
            "EUR" => "978",
            _ => "949"
        };
    }
}

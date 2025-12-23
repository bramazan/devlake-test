using System.Globalization;
using Payment.Domain.Entities;
using Payment.Domain.Interfaces;
using Payment.Domain.Models;
using Payment.Infrastructure.Connectors.Akbank.Models;

namespace Payment.Infrastructure.Connectors.Akbank;

public class AkbankTransformer : IConnectorTransformer<AkbankRequest, AkbankResponse>
{
    public AkbankRequest TransformRequest(PaymentRequest request, ConnectorConfiguration config)
    {
        var akbankRequest = new AkbankRequest
        {
            Mode = "PROD", 
            Version = "1.0",
            Auth = new AkbankAuth
            {
                ClientId = config.Username, // Assuming XML auth uses Username/Password
                Password = config.Password,
                Mode = "PROD"
            },
            Order = new AkbankOrder
            {
                OrderId = request.Order?.Id ?? request.TransactionId,
                TransId = request.TransactionId,
                GroupId = "", 
                Currency = MapCurrency(request.Amount.Currency),
                Amount = request.Amount.Amount.ToString("F2", CultureInfo.InvariantCulture),
                Installment = request.Installment > 1 ? request.Installment.ToString() : "",
                Card = new AkbankCard
                {
                    Number = request.Card.Number,
                    Expiry = $"{request.Card.ExpireMonth:D2}{request.Card.ExpireYear[^2..]}", // MMYY
                    Cvv = request.Card.Cvv,
                    CardHolder = request.Card.HolderName
                }
            }
        };

        if (request.Metadata.TryGetValue("SubMerchantKey", out var subMerchantKey))
        {
            akbankRequest.Order.SubMerchantKey = subMerchantKey;
        }

        if (request.Metadata.TryGetValue("SubMerchantType", out var subMerchantType))
        {
            akbankRequest.Order.SubMerchantType = subMerchantType;
        }

        return akbankRequest;
    }

    public PaymentResponse TransformResponse(AkbankResponse response, PaymentRequest originalRequest)
    {
        var isSuccess = response.ResponseCode == "00";

        var paymentResponse = new PaymentResponse
        {
            IsSuccess = isSuccess,
            TransactionId = originalRequest.TransactionId,
            PaymentId = originalRequest.Order?.Id ?? response.TransId,
            ConnectorPaymentId = response.TransId,
            AuthCode = response.AuthCode,
            HostReference = response.HostRefNum,
            Connector = "Akbank",
            Amount = originalRequest.Amount,
            Installment = originalRequest.Installment,
            Card = originalRequest.Card,
            Timestamp = DateTime.UtcNow
        };

        if (!isSuccess)
        {
            paymentResponse.Error = MapError(response.ResponseCode, response.ErrMsg);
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

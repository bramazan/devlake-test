using System.Globalization;
using Payment.Domain.Entities;
using Payment.Domain.Interfaces;
using Payment.Domain.Models;
using Payment.Infrastructure.Connectors.Anadolubank.Models;

namespace Payment.Infrastructure.Connectors.Anadolubank;

public class AnadolubankTransformer : IConnectorTransformer<AnadolubankRequest, AnadolubankResponse>
{
    public AnadolubankRequest TransformRequest(PaymentRequest request, ConnectorConfiguration config)
    {
        var anadolubankRequest = new AnadolubankRequest
        {
            Mode = "PROD", 
            Version = "1.0",
            Auth = new AnadolubankAuth
            {
                ClientId = config.ClientId?.Value,
                Password = config.ClientSecret?.Value,
                Mode = "PROD"
            },
            Order = new AnadolubankOrder
            {
                OrderId = request.Order?.Id ?? request.TransactionId,
                TransId = request.TransactionId,
                GroupId = "", 
                Currency = MapCurrency(request.Amount.Currency),
                Amount = request.Amount.Amount.ToString("F2", CultureInfo.InvariantCulture),
                Installment = request.Installment > 1 ? request.Installment.ToString() : "",
                Card = new AnadolubankCard
                {
                    Number = request.Card.Number,
                    Expiry = $"{request.Card.ExpireMonth:D2}{request.Card.ExpireYear[^2..]}", // MMYY format
                    Cvv = request.Card.Cvv,
                    CardHolder = request.Card.HolderName
                }
            }
        };

        if (request.Metadata.TryGetValue("SubMerchantKey", out var subMerchantKey))
        {
            anadolubankRequest.Order.SubMerchantKey = subMerchantKey;
        }

        if (request.Metadata.TryGetValue("SubMerchantType", out var subMerchantType))
        {
            anadolubankRequest.Order.SubMerchantType = subMerchantType;
        }

        return anadolubankRequest;
    }

    public PaymentResponse TransformResponse(AnadolubankResponse response, PaymentRequest originalRequest)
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
            Connector = "Anadolubank",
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

using System.Globalization;
using Payment.Domain.Entities;
using Payment.Domain.Interfaces;
using Payment.Domain.Models;
using Payment.Infrastructure.Connectors.DenizBank.Models;

namespace Payment.Infrastructure.Connectors.DenizBank;

public class DenizBankTransformer : IConnectorTransformer<DenizBankRequest, DenizBankResponse>
{
    public DenizBankRequest TransformRequest(PaymentRequest request, ConnectorConfiguration config)
    {
        var denizRequest = new DenizBankRequest
        {
            Mode = "PROD", 
            Version = "1.0",
            Auth = new DenizBankAuth
            {
                ClientId = config.ClientId?.Value,
                Password = config.ClientSecret?.Value,
                Mode = "PROD"
            },
            Order = new DenizBankOrder
            {
                OrderId = request.Order?.Id ?? request.TransactionId,
                TransId = request.TransactionId,
                GroupId = "", 
                Currency = MapCurrency(request.Amount.Currency),
                Amount = request.Amount.Amount.ToString("F2", CultureInfo.InvariantCulture),
                Installment = request.Installment > 1 ? request.Installment.ToString() : "",
                Card = new DenizBankCard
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
            denizRequest.Order.SubMerchantKey = subMerchantKey;
        }

        return denizRequest;
    }

    public PaymentResponse TransformResponse(DenizBankResponse response, PaymentRequest originalRequest)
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
            Connector = "DenizBank",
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

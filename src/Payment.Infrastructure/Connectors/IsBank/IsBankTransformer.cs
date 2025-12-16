using System.Globalization;
using Payment.Domain.Entities;
using Payment.Domain.Interfaces;
using Payment.Domain.Models;
using Payment.Infrastructure.Connectors.IsBank.Models;

namespace Payment.Infrastructure.Connectors.IsBank;

public class IsBankTransformer : IConnectorTransformer<IsBankRequest, IsBankResponse>
{
    public IsBankRequest TransformRequest(PaymentRequest request, ConnectorConfiguration config)
    {
        var isBankRequest = new IsBankRequest
        {
            Mode = "PROD",
            Version = "1.0",
            Auth = new IsBankAuth
            {
                ClientId = config.ClientId?.Value,
                Password = config.ClientSecret?.Value,
                Mode = "PROD"
            },
            Order = new IsBankOrder
            {
                OrderId = request.Order?.Id ?? request.TransactionId,
                TransId = request.TransactionId,
                GroupId = "",
                Currency = MapCurrency(request.Amount.Currency),
                Amount = request.Amount.Amount.ToString("F2", CultureInfo.InvariantCulture),
                Installment = request.Installment > 1 ? request.Installment.ToString() : "",
                Card = new IsBankCard
                {
                    Number = request.Card.Number,
                    Expiry = $"{request.Card.ExpireMonth}{request.Card.ExpireYear}",
                    Cvv = request.Card.Cvv,
                    CardHolder = request.Card.HolderName
                }
            }
        };

        if (request.Metadata.TryGetValue("SubMerchantKey", out var subMerchantKey))
        {
            isBankRequest.Order.SubMerchantKey = subMerchantKey;
        }

        if (request.Metadata.TryGetValue("SubMerchantType", out var subMerchantType))
        {
            isBankRequest.Order.SubMerchantType = subMerchantType;
        }

        return isBankRequest;
    }

    public PaymentResponse TransformResponse(IsBankResponse response, PaymentRequest originalRequest)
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
            Connector = "IsBank",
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

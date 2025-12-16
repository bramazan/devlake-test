using System.Globalization;
using Payment.Domain.Models;
using Payment.Domain.Entities;
using Payment.Infrastructure.Connectors.Vakifbank.Models;

namespace Payment.Infrastructure.Connectors.Vakifbank;

public class VakifbankTransformer
{
    public VakifbankRequest TransformRequest(PaymentRequest request, ConnectorConfiguration config)
    {
        var year = request.Card.ExpireYear;
        if (year.Length == 4) year = year.Substring(2, 2);
        
        var month = request.Card.ExpireMonth.PadLeft(2, '0');
        var expiry = $"{year}{month}"; // YYMM

        return new VakifbankRequest
        {
            MerchantId = config.ClientId?.Value ?? string.Empty,
            Password = config.ClientSecret?.Value ?? string.Empty,
            TerminalNo = config.StoreKey?.Value ?? string.Empty, // Assuming StoreKey is used for TerminalId
            Pan = request.Card.Number,
            Expiry = expiry,
            Cvv = request.Card.Cvv,
            Amount = request.Amount.Amount,
            CurrencyAmount = request.Amount.Amount,
            CurrencyCode = request.Amount.Currency == "TRY" ? "949" : "840",
            TransactionType = "Sale",
            OrderId = request.Order?.Id ?? request.TransactionId
        };
    }

    public PaymentResponse TransformResponse(VakifbankResponse response, PaymentRequest originalRequest)
    {
        var isSuccess = response.ResultCode == "0000" || response.ResultCode == "00";

        var paymentResponse = new PaymentResponse
        {
            IsSuccess = isSuccess,
            TransactionId = originalRequest.TransactionId,
            ConnectorPaymentId = response.TransactionId,
            AuthCode = response.AuthCode,
            Connector = "Vakifbank",
            Amount = originalRequest.Amount,
            Installment = originalRequest.Installment,
            Card = originalRequest.Card, // Assuming we pass it back or leave it 
            Timestamp = DateTime.UtcNow // HostDate parsing omitted for brevity/safety
        };

        if (!isSuccess)
        {
            paymentResponse.Error = new PaymentError
            {
                Code = response.ResultCode,
                Message = $"{response.ResultCode} - {response.ResultDetail}",
                ConnectorCode = response.ResultCode,
                ConnectorMessage = response.ResultDetail
            };
        }

        return paymentResponse;
    }
}

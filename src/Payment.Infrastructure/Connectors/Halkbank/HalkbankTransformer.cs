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
            Name = config.Username,     // API User
            Password = config.Password,  // API Password
            ClientId = config.TerminalId, // Terminal ID / Store ID usually maps here for Nestpay
            Type = "Auth", // Sale
            OrderId = !string.IsNullOrEmpty(request.ExternalId) ? request.ExternalId : (request.BasketId ?? request.TransactionId),
            GroupId = request.BasketId ?? "",
            Currency = MapCurrency(request.Amount.Currency),
            Taksit = request.Installment > 1 ? request.Installment.ToString() : "",
            Number = request.Card.Number,
            Expires = $"{request.Card.ExpireMonth.PadLeft(2, '0')}/{request.Card.ExpireYear}", // MM/yyyy format for Nestpay
            Cvv2Val = request.Card.Cvv,
            Total = request.Amount.Amount.ToString("F2", CultureInfo.InvariantCulture),
            
            // Rich Data Mapping
            Email = request.Buyer?.Email ?? "",
            IPAddress = request.Buyer?.IpAddress ?? "",
            Extra = request.Description ?? "", // Mapping Description to Extra (or could be custom field)
            
            BillTo = request.BillingAddress != null ? MapAddress(request.BillingAddress, request.Buyer) : null,
            ShipTo = request.ShippingAddress != null ? MapAddress(request.ShippingAddress, request.Buyer) : null,
            OrderItemList = request.BasketItems?.Select(MapOrderItem).ToList()
        };

        return halkbankRequest;
    }

    private HalkbankAddress MapAddress(AddressInfo address, BuyerInfo? buyer)
    {
        return new HalkbankAddress
        {
            Name = address.ContactName ?? buyer?.Name + " " + buyer?.Surname,
            Street1 = address.Address,
            City = address.City,
            PostalCode = address.PostalCode,
            Country = address.Country,
            TelVoice = buyer?.Phone ?? ""
        };
    }

    private HalkbankOrderItem MapOrderItem(BasketItemInfo item)
    {
        return new HalkbankOrderItem
        {
            Id = item.Id ?? "",
            ProductCode = item.Id ?? "",
            ItemNumber = item.Id ?? "",
            Qty = item.Quantity,
            Desc = item.Name ?? "",
            Price = item.Price?.Amount.ToString("F2", CultureInfo.InvariantCulture) ?? "0.00",
            Total = ((item.Price?.Amount ?? 0) * item.Quantity).ToString("F2", CultureInfo.InvariantCulture)
        };
    }

    public PaymentResponse TransformResponse(HalkbankResponse response, PaymentRequest originalRequest)
    {
        // Nestpay response success check: Response == "Approved" (or ProcReturnCode == "00")
        var isSuccess = response.Response == "Approved";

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
            var errorMsg = !string.IsNullOrEmpty(response.ErrMsg) ? response.ErrMsg : response.Response;
            var code = !string.IsNullOrEmpty(response.ProcReturnCode) ? response.ProcReturnCode : "UNKNOWN";
            
            // Check Extra Error Code
            if (response.Extra != null && !string.IsNullOrEmpty(response.Extra.ErrorCode))
            {
               code += $"-{response.Extra.ErrorCode}";
            }

            paymentResponse.Error = MapError(code, errorMsg);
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

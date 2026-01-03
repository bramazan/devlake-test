using System.Collections.Generic;
using System.Globalization;
using System.Linq;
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
            // Zorunlu Alanlar
            Name = config.Username, // NestPay API user (Name field)
            Password = config.Password, // NestPay API password
            ClientId = config.TerminalId, // NestPay terminal/merchant ID
            Type = "Auth", // Default to Auth

            // İşlem Bilgileri
            OrderId = request.TransactionId,
            Total = request.Amount.Amount.ToString("F2", CultureInfo.InvariantCulture), // Format amount
            Currency = MapCurrency(request.Amount.Currency),

            // Kart Bilgileri
            Number = request.Card.Number,
            Expires = $"{request.Card.ExpireMonth}/{request.Card.ExpireYear}",
            Cvv2Val = request.Card.Cvv,
            Instalment = request.Installment > 1 ? request.Installment.ToString() : "", // Taksit - Taksitsiz işlemlerde boş

            // Müşteri Bilgileri
            IPAddress = request.Buyer?.IpAddress,
            Email = request.Buyer?.Email,
            UserId = request.Buyer?.Id
        };

        // Fatura Adresi Mapping
        if (request.BillingAddress != null)
        {
            cc5Request.BillTo = new BillToInfo
            {
                Name = request.BillingAddress.ContactName,
                Street1 = request.BillingAddress.Address,
                City = request.BillingAddress.City,
                PostalCode = request.BillingAddress.PostalCode,
                Country = request.BillingAddress.Country
                // Company, Street2, Street3, StateProv, TelVoice null kalabilir
            };

            // Buyer name'i BillTo.Name için kullan eğer ContactName yoksa
            if (string.IsNullOrWhiteSpace(cc5Request.BillTo.Name) && request.Buyer != null)
            {
                cc5Request.BillTo.Name = $"{request.Buyer.Name} {request.Buyer.Surname}".Trim();
            }
        }

        // Teslimat Adresi Mapping
        if (request.ShippingAddress != null)
        {
            cc5Request.ShipTo = new ShipToInfo
            {
                Name = request.ShippingAddress.ContactName,
                Street1 = request.ShippingAddress.Address,
                City = request.ShippingAddress.City,
                PostalCode = request.ShippingAddress.PostalCode,
                Country = request.ShippingAddress.Country
            };

            // Buyer name'i ShipTo.Name için kullan eğer ContactName yoksa
            if (string.IsNullOrWhiteSpace(cc5Request.ShipTo.Name) && request.Buyer != null)
            {
                cc5Request.ShipTo.Name = $"{request.Buyer.Name} {request.Buyer.Surname}".Trim();
            }
        }

        // Sepet Ürünleri Mapping
        if (request.BasketItems != null && request.BasketItems.Any())
        {
            cc5Request.OrderItemList = request.BasketItems.Select((item, index) => new OrderItem
            {
                Id = item.Id,
                ItemNumber = (index + 1).ToString(), // Sıra numarası
                ProductCode = item.Id, // Ürün ID'sini ProductCode olarak kullan
                Qty = item.Quantity.ToString(),
                Desc = item.Name,
                Price = item.Price.Amount.ToString("F2", CultureInfo.InvariantCulture),
                Total = (item.Price.Amount * item.Quantity).ToString("F2", CultureInfo.InvariantCulture)
            }).ToList();
        }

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

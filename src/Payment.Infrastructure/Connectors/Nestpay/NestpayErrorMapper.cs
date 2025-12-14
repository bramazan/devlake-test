using Payment.Domain.Models;

namespace Payment.Infrastructure.Connectors.Nestpay;

public static class NestpayErrorMapper
{
    public static string MapErrorCode(string nestpayCode)
    {
        return nestpayCode switch
        {
            "00" => "SUCCESS",
            "01" => "ERR_PAYMENT_DECLINED",
            "05" => "ERR_PAYMENT_DECLINED",
            "12" => "ERR_VALIDATION_INVALID_TRANSACTION",
            "51" => "ERR_PAYMENT_INSUFFICIENT_FUNDS",
            "54" => "ERR_PAYMENT_CARD_EXPIRED",
            "82" => "ERR_PAYMENT_INVALID_CVV",
            "91" => "ERR_CONNECTOR_UNAVAILABLE",
            _ => "ERR_PAYMENT_GENERIC"
        };
    }

    public static PaymentError MapError(string code, string message)
    {
        var standardCode = MapErrorCode(code);
        return new PaymentError
        {
            Code = standardCode,
            Message = message,
            ConnectorCode = code,
            ConnectorMessage = message
        };
    }
}

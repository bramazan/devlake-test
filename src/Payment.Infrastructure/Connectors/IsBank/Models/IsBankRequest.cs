using System.Xml.Serialization;

namespace Payment.Infrastructure.Connectors.IsBank.Models;

[XmlRoot("IsBankRequest")] // Similar structure to Halkbank/Nestpay
public class IsBankRequest
{
    public string Mode { get; set; } = "PROD";
    public string Version { get; set; } = "1.0";
    
    [XmlElement("Auth")]
    public IsBankAuth Auth { get; set; }

    [XmlElement("Order")]
    public IsBankOrder Order { get; set; }
}

public class IsBankAuth
{
    public string ClientId { get; set; }
    public string Password { get; set; }
    public string Mode { get; set; }
}

public class IsBankOrder
{
    public string OrderId { get; set; }
    public string GroupId { get; set; }
    public string TransId { get; set; }
    public string Currency { get; set; }
    public string Amount { get; set; }
    public string Installment { get; set; }
    public string SubMerchantKey { get; set; }
    public string SubMerchantType { get; set; }
    
    [XmlElement("Card")]
    public IsBankCard Card { get; set; }
}

public class IsBankCard
{
    public string Number { get; set; }
    public string Expiry { get; set; }
    public string Cvv { get; set; }
    public string CardHolder { get; set; }
}

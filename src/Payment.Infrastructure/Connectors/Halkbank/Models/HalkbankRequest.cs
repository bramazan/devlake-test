using System.Xml.Serialization;

namespace Payment.Infrastructure.Connectors.Halkbank.Models;

[XmlRoot("HalkbankRequest")]
public class HalkbankRequest
{
    public string Mode { get; set; } = "PROD";
    public string Version { get; set; } = "1.0";
    
    [XmlElement("Auth")]
    public HalkbankAuth Auth { get; set; }

    [XmlElement("Order")]
    public HalkbankOrder Order { get; set; }
}

public class HalkbankAuth
{
    public string ClientId { get; set; }
    public string Password { get; set; }
    public string Mode { get; set; }
}

public class HalkbankOrder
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
    public HalkbankCard Card { get; set; }
}

public class HalkbankCard
{
    public string Number { get; set; }
    public string Expiry { get; set; }
    public string Cvv { get; set; }
    public string CardHolder { get; set; }
}

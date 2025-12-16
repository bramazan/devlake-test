using System.Xml.Serialization;

namespace Payment.Infrastructure.Connectors.Anadolubank.Models;

[XmlRoot("AnadolubankRequest")]
public class AnadolubankRequest
{
    public string Mode { get; set; } = "PROD";
    public string Version { get; set; } = "1.0";
    
    [XmlElement("Auth")]
    public AnadolubankAuth Auth { get; set; }

    [XmlElement("Order")]
    public AnadolubankOrder Order { get; set; }
}

public class AnadolubankAuth
{
    public string ClientId { get; set; }
    public string Password { get; set; }
    public string Mode { get; set; }
}

public class AnadolubankOrder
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
    public AnadolubankCard Card { get; set; }
}

public class AnadolubankCard
{
    public string Number { get; set; }
    public string Expiry { get; set; }
    public string Cvv { get; set; }
    public string CardHolder { get; set; }
}

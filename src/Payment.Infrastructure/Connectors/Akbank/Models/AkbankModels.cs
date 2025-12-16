using System.Xml.Serialization;

namespace Payment.Infrastructure.Connectors.Akbank.Models;

[XmlRoot("AkbankRequest")]
public class AkbankRequest
{
    public string Mode { get; set; } = "PROD";
    public string Version { get; set; } = "1.0";
    
    [XmlElement("Auth")]
    public AkbankAuth Auth { get; set; }

    [XmlElement("Order")]
    public AkbankOrder Order { get; set; }
}

public class AkbankAuth
{
    public string ClientId { get; set; }
    public string Password { get; set; }
    public string Mode { get; set; }
}

public class AkbankOrder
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
    public AkbankCard Card { get; set; }
}

public class AkbankCard
{
    public string Number { get; set; }
    public string Expiry { get; set; }
    public string Cvv { get; set; }
    public string CardHolder { get; set; }
}

[XmlRoot("AkbankResponse")]
public class AkbankResponse
{
    public string GroupId { get; set; }
    public string TransId { get; set; }
    public string ResponseCode { get; set; }
    public string AuthCode { get; set; }
    public string HostRefNum { get; set; }
    public string ProcReturnCode { get; set; }
    public string ErrMsg { get; set; }
}

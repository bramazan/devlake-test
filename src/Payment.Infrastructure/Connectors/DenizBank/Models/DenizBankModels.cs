using System.Xml.Serialization;

namespace Payment.Infrastructure.Connectors.DenizBank.Models;

[XmlRoot("DenizBankRequest")]
public class DenizBankRequest
{
    public string Mode { get; set; } = "PROD";
    public string Version { get; set; } = "1.0";
    
    [XmlElement("Auth")]
    public DenizBankAuth Auth { get; set; }

    [XmlElement("Order")]
    public DenizBankOrder Order { get; set; }
}

public class DenizBankAuth
{
    public string ClientId { get; set; }
    public string Password { get; set; }
    public string Mode { get; set; }
}

public class DenizBankOrder
{
    public string OrderId { get; set; }
    public string GroupId { get; set; }
    public string TransId { get; set; }
    public string Currency { get; set; }
    public string Amount { get; set; }
    public string Installment { get; set; }
    public string SubMerchantKey { get; set; }
    
    [XmlElement("Card")]
    public DenizBankCard Card { get; set; }
}

public class DenizBankCard
{
    public string Number { get; set; }
    public string Expiry { get; set; }
    public string Cvv { get; set; }
    public string CardHolder { get; set; }
}

[XmlRoot("DenizBankResponse")]
public class DenizBankResponse
{
    public string GroupId { get; set; }
    public string TransId { get; set; }
    public string ResponseCode { get; set; }
    public string AuthCode { get; set; }
    public string HostRefNum { get; set; }
    public string ErrMsg { get; set; }
}

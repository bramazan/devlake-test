using System.Xml.Serialization;

namespace Payment.Infrastructure.Connectors.Nestpay.Models;

[XmlRoot("CC5Request")]
public class CC5Request
{
    public string Name { get; set; }
    public string Password { get; set; }
    public string ClientId { get; set; }
    public string Type { get; set; } // Auth, PreAuth, PostAuth, Void, Credit
    public string OrderId { get; set; }
    public string Total { get; set; }
    public string Currency { get; set; }
    public string Number { get; set; }
    public string Expires { get; set; } // MM/YYYY
    public string Cvv2Val { get; set; }
    public string Taksit { get; set; }

    // 3D Secure Fields
    [XmlElement("PayerSecurityLevel")]
    public string PayerSecurityLevel { get; set; } // ECI

    [XmlElement("PayerTxnId")]
    public string PayerTxnId { get; set; } // XID

    [XmlElement("PayerAuthenticationCode")]
    public string PayerAuthenticationCode { get; set; } // CAVV

    [XmlElement("Md")]
    public string Md { get; set; } // MD
}

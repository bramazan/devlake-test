using System.Xml.Serialization;

namespace Payment.Infrastructure.Connectors.IsBank.Models;

[XmlRoot("IsBankResponse")]
public class IsBankResponse
{
    [XmlElement("ResponseCode")]
    public string ResponseCode { get; set; }

    [XmlElement("ResponseMessage")]
    public string ResponseMessage { get; set; }

    [XmlElement("OrderId")]
    public string OrderId { get; set; }

    [XmlElement("TransId")]
    public string TransId { get; set; }

    [XmlElement("AuthCode")]
    public string AuthCode { get; set; }

    [XmlElement("HostRefNum")]
    public string HostRefNum { get; set; }
}

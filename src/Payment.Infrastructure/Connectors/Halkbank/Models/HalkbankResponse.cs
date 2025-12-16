using System.Xml.Serialization;

namespace Payment.Infrastructure.Connectors.Halkbank.Models;

[XmlRoot("HalkbankResponse")]
public class HalkbankResponse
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

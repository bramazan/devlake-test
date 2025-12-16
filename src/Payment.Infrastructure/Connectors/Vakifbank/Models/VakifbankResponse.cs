using System.Xml.Serialization;

namespace Payment.Infrastructure.Connectors.Vakifbank.Models;

[XmlRoot("VposResponse")]
public class VakifbankResponse
{
    [XmlElement("ResultCode")]
    public string ResultCode { get; set; } = string.Empty;

    [XmlElement("ResultDetail")]
    public string ResultDetail { get; set; } = string.Empty;

    [XmlElement("AuthCode")]
    public string AuthCode { get; set; } = string.Empty;

    [XmlElement("HostDate")]
    public string HostDate { get; set; } = string.Empty;

    [XmlElement("TransactionId")]
    public string TransactionId { get; set; } = string.Empty; // Bank's unique ID
}

using System.Xml.Serialization;

namespace Payment.Infrastructure.Connectors.Halkbank.Models;

[XmlRoot("CC5Response")]
public class HalkbankResponse
{
    [XmlElement("Response")]
    public string Response { get; set; } = string.Empty; // "Approved" or "Error"

    [XmlElement("ProcReturnCode")]
    public string ProcReturnCode { get; set; } = string.Empty; // "00", "99" etc.

    [XmlElement("ErrMsg")]
    public string ErrMsg { get; set; } = string.Empty;

    [XmlElement("OrderId")]
    public string OrderId { get; set; } = string.Empty;

    [XmlElement("GroupId")]
    public string GroupId { get; set; } = string.Empty;

    [XmlElement("TransId")]
    public string TransId { get; set; } = string.Empty;

    [XmlElement("AuthCode")]
    public string AuthCode { get; set; } = string.Empty;

    [XmlElement("HostRefNum")]
    public string HostRefNum { get; set; } = string.Empty;

    [XmlElement("Extra")]
    public CC5ResponseExtra Extra { get; set; } = new();
}

public class CC5ResponseExtra
{
    [XmlElement("ERRORCODE")]
    public string ErrorCode { get; set; } = string.Empty;
}

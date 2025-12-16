using System.Xml.Serialization;

namespace Payment.Infrastructure.Connectors.Anadolubank.Models;

[XmlRoot("AnadolubankResponse")]
public class AnadolubankResponse
{
    public string GroupId { get; set; }
    public string TransId { get; set; }
    public string ResponseCode { get; set; }
    public string AuthCode { get; set; }
    public string HostRefNum { get; set; }
    public string ProcReturnCode { get; set; }
    public string ErrMsg { get; set; }
}

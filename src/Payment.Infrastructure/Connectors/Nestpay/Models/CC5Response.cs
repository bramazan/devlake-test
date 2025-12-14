using System.Xml.Serialization;

namespace Payment.Infrastructure.Connectors.Nestpay.Models;

[XmlRoot("CC5Response")]
public class CC5Response
{
    public string OrderId { get; set; }
    public string GroupId { get; set; }
    public string Response { get; set; } // Approved, Declined, Error
    public string AuthCode { get; set; }
    public string HostRefNum { get; set; }
    public string ProcReturnCode { get; set; }
    public string TransId { get; set; }
    public string ErrMsg { get; set; }
}

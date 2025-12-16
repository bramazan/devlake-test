using System.Xml.Serialization;

namespace Payment.Infrastructure.Connectors.Vakifbank.Models;

[XmlRoot("VposRequest")]
public class VakifbankRequest
{
    [XmlElement("MerchantId")]
    public string MerchantId { get; set; } = string.Empty;

    [XmlElement("Password")]
    public string Password { get; set; } = string.Empty;

    [XmlElement("TerminalNo")]
    public string TerminalNo { get; set; } = string.Empty;

    [XmlElement("Pan")]
    public string Pan { get; set; } = string.Empty;

    [XmlElement("Expiry")]
    public string Expiry { get; set; } = string.Empty; // YYMM

    [XmlElement("Cvv")]
    public string Cvv { get; set; } = string.Empty;

    [XmlElement("Amount")]
    public decimal Amount { get; set; }

    [XmlElement("CurrencyAmount")]
    public decimal CurrencyAmount { get; set; } // Usually same as Amount

    [XmlElement("CurrencyCode")]
    public string CurrencyCode { get; set; } = "949"; // TRY

    [XmlElement("TransactionType")]
    public string TransactionType { get; set; } = "Sale";

    [XmlElement("OrderId")]
    public string OrderId { get; set; } = string.Empty;
}

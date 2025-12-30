using System.Xml.Serialization;

namespace Payment.Infrastructure.Connectors.Halkbank.Models;

[XmlRoot("CC5Request")]
public class HalkbankRequest
{
    [XmlElement("Name")]
    public string Name { get; set; } = string.Empty;

    [XmlElement("Password")]
    public string Password { get; set; } = string.Empty;

    [XmlElement("ClientId")]
    public string ClientId { get; set; } = string.Empty;

    [XmlElement("Type")]
    public string Type { get; set; } = "Auth"; // Auth or PreAuth

    [XmlElement("OrderId")]
    public string OrderId { get; set; } = string.Empty;
    
    [XmlElement("GroupId")]
    public string GroupId { get; set; } = string.Empty;

    [XmlElement("Total")]
    public string Total { get; set; } = string.Empty; // Amount

    [XmlElement("Currency")]
    public string Currency { get; set; } = string.Empty; // ISO Code e.g. 949

    [XmlElement("Number")]
    public string Number { get; set; } = string.Empty;

    [XmlElement("Expires")]
    public string Expires { get; set; } = string.Empty; // MM/yyyy

    [XmlElement("Cvv2Val")]
    public string Cvv2Val { get; set; } = string.Empty;

    [XmlElement("Taksit")]
    public string Taksit { get; set; } = string.Empty; // Installment count
    
    [XmlElement("Email")]
    public string Email { get; set; } = string.Empty;
    
    [XmlElement("IPAddress")]
    public string IPAddress { get; set; } = string.Empty; // Buyer Ip
    
    [XmlElement("BillTo")]
    public HalkbankAddress? BillTo { get; set; }
    
    [XmlElement("ShipTo")]
    public HalkbankAddress? ShipTo { get; set; }
    
    [XmlElement("Extra")]
    public string Extra { get; set; } = string.Empty; // Description or Custom Fields
    
    [XmlElement("OrderItemList")]
    public List<HalkbankOrderItem>? OrderItemList { get; set; }
    
    // 3D Secure fields
    [XmlElement("PayerSecurityLevel")]
    public string? PayerSecurityLevel { get; set; } // ECI value from 3D callback
    
    [XmlElement("PayerTxnId")]
    public string? PayerTxnId { get; set; } // XID value from 3D callback
    
    [XmlElement("PayerAuthenticationCode")]
    public string? PayerAuthenticationCode { get; set; } // CAVV value from 3D callback
}

public class HalkbankAddress
{
    [XmlElement("Name")]
    public string Name { get; set; } = string.Empty;
    
    [XmlElement("Street1")]
    public string Street1 { get; set; } = string.Empty;
    
    [XmlElement("Street2")]
    public string Street2 { get; set; } = string.Empty;
    
    [XmlElement("City")]
    public string City { get; set; } = string.Empty;
    
    [XmlElement("StateProv")]
    public string StateProv { get; set; } = string.Empty;
    
    [XmlElement("PostalCode")]
    public string PostalCode { get; set; } = string.Empty;
    
    [XmlElement("Country")]
    public string Country { get; set; } = string.Empty;
    
    [XmlElement("Company")]
    public string Company { get; set; } = string.Empty;
    
    [XmlElement("TelVoice")]
    public string TelVoice { get; set; } = string.Empty;
}

[XmlRoot("OrderItem")]
public class HalkbankOrderItem
{
    [XmlElement("Id")]
    public string Id { get; set; } = string.Empty;
    
    [XmlElement("ItemNumber")]
    public string ItemNumber { get; set; } = string.Empty;
    
    [XmlElement("ProductCode")]
    public string ProductCode { get; set; } = string.Empty;
    
    [XmlElement("Qty")]
    public int Qty { get; set; }
    
    [XmlElement("Desc")]
    public string Desc { get; set; } = string.Empty;
    
    [XmlElement("Price")]
    public string Price { get; set; } = string.Empty;
    
    [XmlElement("Total")]
    public string Total { get; set; } = string.Empty;
}

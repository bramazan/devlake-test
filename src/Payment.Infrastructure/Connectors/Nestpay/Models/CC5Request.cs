using System.Collections.Generic;
using System.Xml.Serialization;

namespace Payment.Infrastructure.Connectors.Nestpay.Models;

[XmlRoot("CC5Request")]
public class CC5Request
{
    // Zorunlu Alanlar
    [XmlElement("Name")]
    public string Name { get; set; } // Kullanıcı Adı - Maksimum 255 karakter

    [XmlElement("Password")]
    public string Password { get; set; } // Şifre - Maksimum 255 karakter

    [XmlElement("ClientId")]
    public string ClientId { get; set; } // Üye İş Yeri Numarası - Maksimum 15 karakter

    [XmlElement("Type")]
    public string Type { get; set; } // İşlem Tipi: Auth, PreAuth, PostAuth, Void, Credit

    // İsteğe Bağlı Temel Alanlar
    [XmlElement("IPAddress")]
    public string IPAddress { get; set; } // Müşterinin IP Adresi - Maksimum 39 karakter

    [XmlElement("Email")]
    public string Email { get; set; } // Müşterinin e-posta Adresi

    [XmlElement("OrderId")]
    public string OrderId { get; set; } // Sipariş Numarası - Maksimum 64 karakter

    [XmlElement("GroupId")]
    public string GroupId { get; set; } // Grup Numarası - Maksimum 64 karakter

    [XmlElement("TransId")]
    public string TransId { get; set; } // İşlem Numarası - Maksimum 64 karakter

    [XmlElement("Total")]
    public string Total { get; set; } // Toplam Tutar - Ondalık ayırıcı "," veya "."

    [XmlElement("Currency")]
    public string Currency { get; set; } // Para Birimi Kodu - ISO 3 rakam (949 for TL)

    [XmlElement("UserId")]
    public string UserId { get; set; } // Kullanıcı Adı - Maksimum 64 karakter

    // Kart Bilgileri
    [XmlElement("Number")]
    public string Number { get; set; } // Kredi Kartı Numarası

    [XmlElement("Expires")]
    public string Expires { get; set; } // Son Kullanma Tarihi - MM/YYYY

    [XmlElement("Cvv2Val")]
    public string Cvv2Val { get; set; } // Güvenlik Numarası - 3 rakam

    [XmlElement("Instalment")]
    public string Instalment { get; set; } // Taksit Adedi - Taksitsiz işlemlerde boş gönderilmeli

    // 3D Secure Alanları
    [XmlElement("PayerSecurityLevel")]
    public string PayerSecurityLevel { get; set; } // ECI - 2 rakam

    [XmlElement("PayerTxnId")]
    public string PayerTxnId { get; set; } // İnternet İşlem Numarası (XID) - Base64, Maksimum 28 karakter

    [XmlElement("PayerAuthenticationCode")]
    public string PayerAuthenticationCode { get; set; } // CAVV - Base64, Maksimum 28 karakter

    [XmlElement("Md")]
    public string Md { get; set; } // MD - Merchant Data

    // Fatura Adresi
    [XmlElement("BillTo")]
    public BillToInfo BillTo { get; set; }

    // Teslimat Adresi
    [XmlElement("ShipTo")]
    public ShipToInfo ShipTo { get; set; }

    // Sipariş Ürün Listesi
    [XmlArray("OrderItemList")]
    [XmlArrayItem("OrderItem")]
    public List<OrderItem> OrderItemList { get; set; }
}

public class BillToInfo
{
    [XmlElement("Name")]
    public string Name { get; set; } // Müşteri Fatura Adresi - Maksimum 255 karakter

    [XmlElement("Company")]
    public string Company { get; set; } // Faturalanacak Şirket İsmi - Maksimum 255 karakter

    [XmlElement("Street1")]
    public string Street1 { get; set; } // Fatura Adres Satırı 1 - Maksimum 255 karakter

    [XmlElement("Street2")]
    public string Street2 { get; set; } // Fatura Adres Satırı 2 - Maksimum 255 karakter

    [XmlElement("Street3")]
    public string Street3 { get; set; } // Fatura Adres Satırı 3 - Maksimum 255 karakter

    [XmlElement("City")]
    public string City { get; set; } // Faturalanacak Şehir - Maksimum 64 karakter

    [XmlElement("StateProv")]
    public string StateProv { get; set; } // Faturalanacak İlçe - Maksimum 32 karakter

    [XmlElement("PostalCode")]
    public string PostalCode { get; set; } // Fatura Posta Kodu - Maksimum 32 karakter

    [XmlElement("Country")]
    public string Country { get; set; } // Faturalanacak Ülke Kodu - Maksimum 3 karakter

    [XmlElement("TelVoice")]
    public string TelVoice { get; set; } // Fatura Telefon Numarası - Maksimum 32 karakter
}

public class ShipToInfo
{
    [XmlElement("Name")]
    public string Name { get; set; } // Müşteri Teslimat Adresi - Maksimum 255 karakter

    [XmlElement("Company")]
    public string Company { get; set; } // Teslimat Yapılacak Şirket - Maksimum 255 karakter

    [XmlElement("Street1")]
    public string Street1 { get; set; } // Teslimat Adres Satırı 1 - Maksimum 255 karakter

    [XmlElement("Street2")]
    public string Street2 { get; set; } // Teslimat Adres Satırı 2 - Maksimum 255 karakter

    [XmlElement("Street3")]
    public string Street3 { get; set; } // Teslimat Adres Satırı 3 - Maksimum 255 karakter

    [XmlElement("City")]
    public string City { get; set; } // Teslimat Yapılacak Şehir - Maksimum 64 karakter

    [XmlElement("StateProv")]
    public string StateProv { get; set; } // Teslimat Yapılacak İlçe - Maksimum 32 karakter

    [XmlElement("PostalCode")]
    public string PostalCode { get; set; } // Teslimat Posta Kodu - Maksimum 32 karakter

    [XmlElement("Country")]
    public string Country { get; set; } // Teslimat Yapılacak Ülke Kodu - Maksimum 3 karakter

    [XmlElement("TelVoice")]
    public string TelVoice { get; set; } // Teslimat Telefon Numarası - Maksimum 32 karakter
}

public class OrderItem
{
    [XmlElement("Id")]
    public string Id { get; set; } // Ürün ID - Maksimum 128 karakter

    [XmlElement("ItemNumber")]
    public string ItemNumber { get; set; } // Ürün Numarası - Maksimum 128 karakter

    [XmlElement("ProductCode")]
    public string ProductCode { get; set; } // Ürün Kodu - Maksimum 64 karakter

    [XmlElement("Qty")]
    public string Qty { get; set; } // Ürün Adedi - Maksimum 32 karakter

    [XmlElement("Desc")]
    public string Desc { get; set; } // Açıklama - Maksimum 128 karakter

    [XmlElement("Price")]
    public string Price { get; set; } // Birim Fiyat - Maksimum 32 karakter

    [XmlElement("Total")]
    public string Total { get; set; } // Toplam Tutar
}

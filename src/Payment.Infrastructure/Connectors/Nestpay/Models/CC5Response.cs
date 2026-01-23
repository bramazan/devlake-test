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
    
    /// <summary>
    /// Extra alanlar - Sorgulama yanıtları ve detaylı işlem bilgileri için
    /// </summary>
    [XmlElement("Extra")]
    public CC5ResponseExtra? Extra { get; set; }
}

/// <summary>
/// CC5Response Extra alanları - Sipariş sorgulama ve raporlama için
/// NestPay dokümantasyonu: Satır 276-304, 466-484
/// </summary>
public class CC5ResponseExtra
{
    /// <summary>Gün sonu numarası</summary>
    [XmlElement("SETTLEID")]
    public string? SettleId { get; set; }
    
    /// <summary>İşlem tarihi - "yyyyMMdd HH:mm:ss"</summary>
    [XmlElement("TRXDATE")]
    public string? TrxDate { get; set; }
    
    /// <summary>Hata kodu</summary>
    [XmlElement("ERRORCODE")]
    public string? ErrorCode { get; set; }
    
    /// <summary>Banka mesajı</summary>
    [XmlElement("HOSTMSG")]
    public string? HostMsg { get; set; }
    
    /// <summary>Nümerik hata kodu</summary>
    [XmlElement("NUMCODE")]
    public string? NumCode { get; set; }
    
    // Sipariş Sorgulama (OrderInquiry) Alanları
    
    /// <summary>İşlem durumu: D(Declined), A(Auth), C(Capture), PN(Pending), CNCL(Cancelled), ERR(Error), S(Sale), R(Reversal), V(Void)</summary>
    [XmlElement("TRANS_STAT")]
    public string? TransStat { get; set; }
    
    /// <summary>İşlem tipi: S(Sale/Auth/PreAuth/PostAuth), C(Credit/Refund)</summary>
    [XmlElement("CHARGE_TYPE_CD")]
    public string? ChargeTypeCd { get; set; }
    
    /// <summary>Ön otorizasyon tutarı (ondalık ayırıcı olmadan)</summary>
    [XmlElement("ORIG_TRANS_AMT")]
    public string? OrigTransAmt { get; set; }
    
    /// <summary>Kapama/Capture tutarı (ondalık ayırıcı olmadan)</summary>
    [XmlElement("CAPTURE_AMT")]
    public string? CaptureAmt { get; set; }
    
    /// <summary>Otorizasyon tarihi - "yyyy-MM-dd HH:mm:ss.S"</summary>
    [XmlElement("AUTH_DTTM")]
    public string? AuthDttm { get; set; }
    
    /// <summary>Kapama tarihi - "yyyy-MM-dd HH:mm:ss.S"</summary>
    [XmlElement("CAPTURE_DTTM")]
    public string? CaptureDttm { get; set; }
    
    /// <summary>Banka onay kodu</summary>
    [XmlElement("AUTH_CODE")]
    public string? AuthCode { get; set; }
    
    /// <summary>Banka referans numarası</summary>
    [XmlElement("HOST_REF_NUM")]
    public string? HostRefNum { get; set; }
    
    /// <summary>İşlem durum kodu</summary>
    [XmlElement("PROC_RET_CD")]
    public string? ProcRetCd { get; set; }
    
    /// <summary>İşlem numarası</summary>
    [XmlElement("TRANS_ID")]
    public string? TransId { get; set; }
    
    /// <summary>Sipariş numarası</summary>
    [XmlElement("ORD_ID")]
    public string? OrdId { get; set; }
    
    /// <summary>Banka tarihi</summary>
    [XmlElement("HOSTDATE")]
    public string? HostDate { get; set; }
    
    /// <summary>Tab ile ayrılmış sipariş durum özeti</summary>
    [XmlElement("ORDERSTATUS")]
    public string? OrderStatus { get; set; }
}


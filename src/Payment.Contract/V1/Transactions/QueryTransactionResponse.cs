namespace Payment.Contract.V1.Transactions;

/// <summary>
/// İşlem sorgulama yanıtı
/// </summary>
public class QueryTransactionResponse
{
    /// <summary>Sorgu başarılı mı</summary>
    public bool IsSuccess { get; set; }
    
    /// <summary>Internal transaction ID</summary>
    public string TransactionId { get; set; } = string.Empty;
    
    /// <summary>Banka sipariş numarası</summary>
    public string? OrderId { get; set; }
    
    /// <summary>Banka işlem numarası</summary>
    public string? BankTransactionId { get; set; }
    
    /// <summary>Banka onay kodu</summary>
    public string? AuthCode { get; set; }
    
    /// <summary>Banka referans numarası</summary>
    public string? HostReference { get; set; }
    
    /// <summary>Genel durum: Approved, Declined, Error</summary>
    public string? Status { get; set; }
    
    /// <summary>İşlem durumu: D(Declined), A(Auth), C(Capture), PN(Pending), CNCL(Cancelled), ERR(Error), S(Sale), R(Reversal), V(Void)</summary>
    public string? TransactionStatus { get; set; }
    
    /// <summary>İşlem tipi: S(Sale), C(Credit/Refund)</summary>
    public string? ChargeType { get; set; }
    
    /// <summary>İşlem durum kodu (00 = başarılı)</summary>
    public string? ProcReturnCode { get; set; }
    
    /// <summary>Orijinal/Ön otorizasyon tutarı</summary>
    public decimal? OriginalAmount { get; set; }
    
    /// <summary>Kapama tutarı</summary>
    public decimal? CapturedAmount { get; set; }
    
    /// <summary>İşlem tutarı</summary>
    public decimal? Amount { get; set; }
    
    /// <summary>Para birimi</summary>
    public string? Currency { get; set; }
    
    /// <summary>Otorizasyon tarihi</summary>
    public DateTime? AuthorizationDate { get; set; }
    
    /// <summary>Kapama tarihi</summary>
    public DateTime? CaptureDate { get; set; }
    
    /// <summary>İşlem tarihi</summary>
    public DateTime? TransactionDate { get; set; }
    
    /// <summary>Gün sonu numarası</summary>
    public string? SettlementId { get; set; }
    
    /// <summary>Hata mesajı</summary>
    public string? ErrorMessage { get; set; }
    
    /// <summary>Hata kodu</summary>
    public string? ErrorCode { get; set; }
}

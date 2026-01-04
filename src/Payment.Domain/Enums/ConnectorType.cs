namespace Payment.Domain.Enums;

public enum ConnectorType
{
    // Nestpay tabanlı bankalar
    Nestpay,           // Genel Nestpay entegrasyonu
    Akbank,            // Akbank (uses Nestpay protocol)
    Halkbank,          // Halkbank (uses Nestpay protocol)
    TFKBNestpay,       // Türkiye Finans Katılım Bankası
    Anadolubank,       // Anadolubank (uses Nestpay protocol)
    
    // Garanti (GVP - Garanti Virtual POS)
    GarantiVPOS,       // Garanti BBVA
    
    // VakıfBank
    Vakifbank,         // VakıfBank VPOS724 (renamed from VakifBankVPOS for consistency)
    
    // İş Bankası
    IsBankVPOS,        // İşbank Sanal POS
    
    // QNB Finansbank
    QNBFinansbank,     // QNB Finansbank
    
    // DenizBank
    DenizBankVPOS,     // DenizBank VPOS
    
    // Diğer Türk Bankaları
    YapiKrediVPOS,     // Yapı Kredi
    ZiraatVPOS,        // Ziraat Bankası
    KuveytTurkVPOS,    // Kuveyt Türk
    EnparaVPOS,        // Enpara (QNB)

    // Genel
    Custom             // Özel entegrasyonlar
}

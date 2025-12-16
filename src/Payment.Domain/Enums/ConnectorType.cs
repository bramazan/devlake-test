namespace Payment.Domain.Enums;

public enum ConnectorType
{
    // Nestpay tabanlı bankalar
    Nestpay,           // Genel Nestpay entegrasyonu
    AkbankNestpay,     // Akbank
    HalkbankNestpay,   // Halkbank
    TFKBNestpay,       // Türkiye Finans Katılım Bankası
    AnadoluNestpay,    // Anadolubank
    
    // Garanti (GVP - Garanti Virtual POS)
    GarantiVPOS,       // Garanti BBVA
    
    // VakıfBank
    VakifBankVPOS,     // VakıfBank VPOS724
    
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
    Halkbank,          // Halkbank
    Anadolubank,       // Anadolubank
    Akbank,            // Akbank
    Vakifbank,         // Vakifbank

    // Genel
    Custom             // Özel entegrasyonlar
}

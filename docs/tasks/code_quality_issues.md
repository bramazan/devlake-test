# Code Quality Issues - Architecture & Best Practice Violations

**Date:** 2026-01-04
**Severity:** High
**Category:** Architecture, Best Practices, Code Quality

## Executive Summary

Proje üzerinde yapılan detaylı incelemelerde önemli mimari sorunlar, SOLID prensip ihlalleri ve kod tekrarları tespit edilmiştir. Bu doküman tespit edilen sorunları öncelik sırasına göre listeler ve çözüm önerileri sunar.

---

## 1. Nestpay ve Halkbank Connector Duplikasyonu

### Problem
- Enum'da hem `Nestpay` hem de `HalkbankNestpay` connector type'ları mevcut ([ConnectorType.cs:6,8](src/Payment.Domain/Enums/ConnectorType.cs#L6-L8))
- Aynı zamanda ayrı bir `Halkbank` connector type'ı var ([ConnectorType.cs:32](src/Payment.Domain/Enums/ConnectorType.cs#L32))
- Fiziksel olarak hem [NestpayConnector.cs](src/Payment.Infrastructure/Connectors/Nestpay/NestpayConnector.cs) hem de [HalkbankConnector.cs](src/Payment.Infrastructure/Connectors/Halkbank/HalkbankConnector.cs) mevcut
- **HalkbankConnector**, Nestpay protokolünü kullanıyor ancak ayrı bir implementasyon olarak yazılmış

### Neden Sorun?
- **DRY İhlali:** Aynı protokol implementasyonu multiple connector'larda tekrar ediliyor
- **Maintainability:** Nestpay protokolünde yapılacak bir değişiklik tüm connector'larda tekrar edilmeli
- **Confusion:** "Halkbank için Nestpay mi yoksa Halkbank connector'ı mı kullanmalıyım?" sorusu belirsizlik yaratıyor
- **Kod Şişkinliği:** Gereksiz kod duplikasyonu

### İlişkili Dosyalar
- [src/Payment.Domain/Enums/ConnectorType.cs](src/Payment.Domain/Enums/ConnectorType.cs)
- [src/Payment.Infrastructure/Connectors/Nestpay/NestpayConnector.cs](src/Payment.Infrastructure/Connectors/Nestpay/NestpayConnector.cs)
- [src/Payment.Infrastructure/Connectors/Halkbank/HalkbankConnector.cs](src/Payment.Infrastructure/Connectors/Halkbank/HalkbankConnector.cs)

### Çözüm Önerisi
1. **Tek Generic Nestpay Connector:** NestpayConnector'ı generic/configurable yap
2. **Bank-Specific Configuration:** Her banka için sadece config dosyası kullan
3. **Enum Cleanup:** HalkbankNestpay, AkbankNestpay gibi duplike enum'ları kaldır, sadece `Nestpay` tut
4. **HalkbankConnector'ı Sil:** Halkbank için Nestpay connector kullan (banka spesifik logic varsa bu NestpayConnector içinde config-based handle et)

---

## 2. Magic String Kullanımı - DefaultApiEndpoint

### Problem
Tüm connector'larda `DefaultApiEndpoint` ve `Default3DEndpoint` gibi magic string'ler const olarak tanımlanmış:

```csharp
// NestpayConnector.cs:15-16
private const string DefaultApiEndpoint = "https://entegrasyon.asseco-see.com.tr/fim/api";
private const string Default3DEndpoint = "https://entegrasyon.asseco-see.com.tr/fim/est3Dgate";
```

**Zaten ConnectorConfiguration entity'sinde bu alanlar mevcut:**
- `ApiEndpointUrl` ([ConnectorConfiguration.cs:25](src/Payment.Domain/Entities/ConnectorConfiguration.cs#L25))
- `ThreeDSecureEndpointUrl` ([ConnectorConfiguration.cs:26](src/Payment.Domain/Entities/ConnectorConfiguration.cs#L26))

### Neden Sorun?
- **Configuration Management Best Practice İhlali:** Configuration veritabanında tutulmalı, kod içine hardcode edilmemeli
- **Flexibility:** Test/Production endpoint switch'i için kod değişikliği gerekiyor
- **Centralization:** Endpoint değişikliği için multiple dosya değişikliği gerekiyor
- **Config Duplication:** Hem DB'de hem kodda aynı bilgi duplicate ediliyor

### İlişkili Dosyalar
- [src/Payment.Infrastructure/Connectors/Nestpay/NestpayConnector.cs:15-16](src/Payment.Infrastructure/Connectors/Nestpay/NestpayConnector.cs#L15-L16)
- [src/Payment.Infrastructure/Connectors/Halkbank/HalkbankConnector.cs:14](src/Payment.Infrastructure/Connectors/Halkbank/HalkbankConnector.cs#L14)
- [src/Payment.Infrastructure/Connectors/Akbank/AkbankConnector.cs:14](src/Payment.Infrastructure/Connectors/Akbank/AkbankConnector.cs#L14)
- [src/Payment.Infrastructure/Connectors/DenizBank/DenizBankConnector.cs:14](src/Payment.Infrastructure/Connectors/DenizBank/DenizBankConnector.cs#L14)
- [src/Payment.Infrastructure/Connectors/IsBank/IsBankConnector.cs:14](src/Payment.Infrastructure/Connectors/IsBank/IsBankConnector.cs#L14)
- [src/Payment.Infrastructure/Connectors/Vakifbank/VakifbankConnector.cs:14](src/Payment.Infrastructure/Connectors/Vakifbank/VakifbankConnector.cs#L14)
- [src/Payment.Infrastructure/Connectors/Anadolubank/AnadolubankConnector.cs:14](src/Payment.Infrastructure/Connectors/Anadolubank/AnadolubankConnector.cs#L14)

### Çözüm Önerisi
1. **Magic string'leri kaldır:** Tüm connector'lardan const endpoint'leri sil
2. **DB Seed Data:** Default endpoint'leri database seed script'ine ekle ([docs/seed_bin_banks.sql](docs/seed_bin_banks.sql))
3. **Fallback Logic Kaldır:** `GetEndpointUrl` metodundaki fallback logic'i kaldır veya exception throw et (endpoint DB'de olmalı)
4. **Validation:** ConnectorConfiguration entity'sinde endpoint validation ekle (null check)

---

## 3. Code Duplication - ExtractXmlValue ve MapErrorCode

### Problem
Aynı utility metodlar multiple connector'larda tekrar tekrar yazılmış:

**ExtractXmlValue metodu 4 connector'da duplicate:**
- [HalkbankConnector.cs:150-155](src/Payment.Infrastructure/Connectors/Halkbank/HalkbankConnector.cs#L150-L155)
- [IsBankConnector.cs:152-157](src/Payment.Infrastructure/Connectors/IsBank/IsBankConnector.cs#L152-L157)
- [VakifbankConnector.cs:148-153](src/Payment.Infrastructure/Connectors/Vakifbank/VakifbankConnector.cs#L148-L153)
- [AnadolubankConnector.cs:146-151](src/Payment.Infrastructure/Connectors/Anadolubank/AnadolubankConnector.cs#L146-L151)

**MapErrorCode metodu 6 connector'da duplicate (farklı isimlerde):**
- [NestpayConnector.cs:344-351](src/Payment.Infrastructure/Connectors/Nestpay/NestpayConnector.cs#L344-L351)
- [IsBankConnector.cs:143-150](src/Payment.Infrastructure/Connectors/IsBank/IsBankConnector.cs#L143-L150)
- [AkbankConnector.cs:152-158](src/Payment.Infrastructure/Connectors/Akbank/AkbankConnector.cs#L152-L158)
- [DenizBankConnector.cs:141-147](src/Payment.Infrastructure/Connectors/DenizBank/DenizBankConnector.cs#L141-L147)
- [VakifbankConnector.cs:140-146](src/Payment.Infrastructure/Connectors/Vakifbank/VakifbankConnector.cs#L140-L146)
- [AnadolubankConnector.cs:138-144](src/Payment.Infrastructure/Connectors/Anadolubank/AnadolubankConnector.cs#L138-L144)

### Neden Sorun?
- **DRY İhlali:** Don't Repeat Yourself prensibinin açık ihlali
- **Maintainability:** Bug fix veya improvement tüm connector'larda tekrar edilmeli
- **Code Smell:** Aynı kod multiple yerde = refactoring zamanı gelmiş demektir

### Çözüm Önerisi
1. **XmlConnectorBase Enhancement:** [XmlConnectorBase.cs](src/Payment.Infrastructure/Connectors/Base/XmlConnectorBase.cs) içine `ExtractXmlValue` metodunu ekle
2. **Error Mapping Service:** Yeni bir `ErrorCodeMappingService` oluştur:
   - Bank-specific error mapping'i configuration-based yap
   - Fallback error codes için default mapping ekle
3. **Shared Utility Class:** Alternatif olarak `ConnectorUtilities` static class oluştur

---

## 4. Kullanılmayan Config Class - NestpayConnectorConfig

### Problem
[NestpayConnectorConfig.cs](src/Payment.Infrastructure/Connectors/Nestpay/NestpayConnectorConfig.cs) adında bir config class mevcut ancak hiçbir yerde kullanılmıyor.

```csharp
public class NestpayConnectorConfig
{
    public string Name { get; set; }
    public string Password { get; set; }
    public string ClientId { get; set; }
    public string EndpointUrl { get; set; }
    public string ThreeDEndpointUrl { get; set; }
}
```

**Gerçekte kullanılan:** [ConnectorConfiguration.cs](src/Payment.Domain/Entities/ConnectorConfiguration.cs) entity

### Neden Sorun?
- **Dead Code:** Kullanılmayan kod confusion yaratır
- **Maintainability:** Developer "Hangisini kullanmalıyım?" sorusu ile karşılaşır
- **Code Bloat:** Gereksiz kod repository'i kirletir

### Çözüm Önerisi
- **NestpayConnectorConfig.cs dosyasını sil**
- Benzer durumda diğer connector'larda unused config class olup olmadığını kontrol et

---

## 5. Backup Dosyası Repository'de - PaymentService.cs.bak

### Problem
[PaymentService.cs.bak](src/Payment.Infrastructure/Services/PaymentService.cs.bak) adında bir backup dosyası repository'de mevcut.

- Dosya boyutu: 65,312 bytes (current file: 51,401 bytes)
- Tarih: 2026-01-04 14:54

### Neden Sorun?
- **Version Control Best Practice İhlali:** Backup dosyaları version control'de tutulmamalı
- **Git Kullanımı:** Git zaten tüm history'yi tutuyor, .bak dosyasına gerek yok
- **.gitignore Eksikliği:** `.bak` dosyaları ignore edilmeli

### Çözüm Önerisi
1. **PaymentService.cs.bak dosyasını sil**
2. **.gitignore update et:**
   ```gitignore
   # Backup files
   *.bak
   *.backup
   *~
   ```
3. **Team eğitimi:** Git workflow best practices hakkında team'e reminder

---

## 6. Interface Segregation Principle (ISP) İhlali Riski

### Problem
Connector'lar hem `IPaymentConnector` hem de `IPreAuthConnector` implement ediyor, ancak bazı metodlar `NotImplementedException` throw ediyor.

**Örnek:**
```csharp
// HalkbankConnector.cs:64-68
public Task<PaymentRouterData<ThreeDSecureInitRequest, ThreeDSecureInitResponse>> Initialize3DSecureAsync(...)
{
    throw new NotImplementedException("Initialize3DSecureAsync is not implemented for Halkbank yet.");
}
```

### Neden Sorun?
- **ISP İhlali:** Interface Segregation Principle - client'lar kullanmadıkları metodlara depend etmemeli
- **Runtime Errors:** Compile-time yerine runtime'da hata bulunuyor
- **Documentation:** Hangi connector hangi feature'ı destekliyor? Kod okunarak anlaşılmıyor

### Çözüm Önerisi
1. **Feature Flags:** Connector level'da feature support flag'leri ekle:
   ```csharp
   public override bool Supports3DSecure => false;
   public override bool SupportsPreAuth => true;
   ```
2. **Optional Interfaces:** Base interface'i parçala:
   - `IPaymentConnector` (base)
   - `I3DSecureConnector` (optional)
   - `IPreAuthConnector` (optional)
3. **Router Enhancement:** Router'da feature support check yap, NotImplementedException yerine meaningful error dön

---

## 7. ConnectorType Enum Karmaşası

### Problem
[ConnectorType.cs](src/Payment.Domain/Enums/ConnectorType.cs) enum'ında duplikasyon ve naming inconsistency var:

```csharp
Nestpay,           // Line 6
AkbankNestpay,     // Line 7
HalkbankNestpay,   // Line 8
AnadoluNestpay,    // Line 10

Halkbank,          // Line 32
Anadolubank,       // Line 33
Akbank,            // Line 34
```

### Neden Sorun?
- **Duplikasyon:** Aynı bankalar için multiple enum value
- **Inconsistency:** Bazı bankalar "BankNameVPOS", bazıları sadece "BankName", bazıları "BankNameNestpay"
- **Confusion:** Hangi enum value kullanılmalı?

### Çözüm Önerisi
1. **Enum Cleanup:**
   - Nestpay-based bankalar için sadece `Nestpay` kullan
   - Bank-specific type'ları kaldır (AkbankNestpay, HalkbankNestpay vs.)
2. **Bank Identification:** Bank bilgisi `ConnectorConfiguration.Name` field'ında tutsun
3. **Protocol-Based Grouping:** Enum sadece protokol/platform bazlı olsun:
   ```csharp
   Nestpay,
   GarantiVPOS,
   VakifBankVPOS,
   IsBankVPOS,
   // etc.
   ```

---

## 8. Base Class Responsibility - XmlConnectorBase

### Problem
[XmlConnectorBase.cs](src/Payment.Infrastructure/Connectors/Base/XmlConnectorBase.cs) sadece XML serialization için base class, ancak:
- Bazı connector'lar JSON kullanıyor ([DenizBankConnector.cs:90](src/Payment.Infrastructure/Connectors/DenizBank/DenizBankConnector.cs#L90))
- Bazı connector'lar form-urlencoded kullanıyor ([AkbankConnector.cs:100](src/Payment.Infrastructure/Connectors/Akbank/AkbankConnector.cs#L100))
- İsimlendirme yanıltıcı: "XML" base class ancak hepsi XML kullanmıyor

### Neden Sorun?
- **Single Responsibility İhlali:** Base class birden fazla protokolü handle ediyor ama isminden belli değil
- **Misleading Naming:** XmlConnectorBase ama JSON da var içinde
- **Future Confusion:** Yeni developer JSON connector için ne yapacağını bilemez

### Çözüm Önerisi
1. **Rename:** `XmlConnectorBase` → `HttpConnectorBase` veya `PaymentConnectorBase`
2. **Protocol Agnostic:** Base class'ı protocol-agnostic yap
3. **Separate Helpers:** XML, JSON, Form serialization için ayrı helper metodlar

---

## Priority Matrix

| Sorun | Severity | Effort | Priority | Impact |
|-------|----------|--------|----------|--------|
| #1 Nestpay-Halkbank Duplikasyonu | High | Medium | **P0** | Architecture |
| #2 Magic String Endpoint'ler | High | Low | **P0** | Configuration |
| #5 .bak Dosyası | Low | Low | **P0** | Cleanup |
| #4 Unused Config Class | Low | Low | **P1** | Cleanup |
| #3 Code Duplication (ExtractXmlValue) | Medium | Low | **P1** | DRY |
| #7 ConnectorType Enum Karmaşası | Medium | Medium | **P2** | Design |
| #6 ISP İhlali | Medium | High | **P2** | Architecture |
| #8 Base Class Naming | Low | Medium | **P3** | Naming |

---

## Action Items

### Immediate (Sprint 1)
- [ ] `PaymentService.cs.bak` dosyasını sil
- [ ] `.gitignore` update et (*.bak ekle)
- [ ] `NestpayConnectorConfig.cs` dosyasını sil
- [ ] Magic string endpoint'leri kaldır, DB seed ekle

### Short-term (Sprint 2-3)
- [ ] `ExtractXmlValue` ve `MapErrorCode` metodlarını base class'a taşı
- [ ] HalkbankConnector analiz et: Nestpay'den farklı logic var mı?
- [ ] ConnectorType enum cleanup - duplike değerleri kaldır

### Mid-term (Sprint 4-6)
- [ ] ISP için feature flag sistemi implementasyonu
- [ ] XmlConnectorBase → HttpConnectorBase rename
- [ ] Connector architecture refactoring (generic Nestpay)

---

## Related Documents
- [docs/rules/ai_rule.md](docs/rules/ai_rule.md) - AI geliştirme kuralları
- [docs/tasks/3d_init_refactoring_tasks.md](docs/tasks/3d_init_refactoring_tasks.md) - 3D init refactoring
- [docs/TESTING_GUIDE.md](docs/TESTING_GUIDE.md) - Test guidelines

---

**Last Updated:** 2026-01-04
**Reviewer:** AI Analysis
**Status:** Ready for Review

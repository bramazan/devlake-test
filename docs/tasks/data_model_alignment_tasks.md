# Veri Modeli Hizalama Görevleri (Data Model Alignment Tasks)

> **Referans Dokümanlar:** 
> - [db_design_v2.md](file:///Users/burak.ramazan/Documents/personal/pos/docs/payment/db_design_v2.md)
> - [database_diagram_v2.dbml](file:///Users/burak.ramazan/Documents/personal/pos/docs/payment/database_diagram_v2.dbml)
> 
> **Tarih:** 2025-12-22

Bu doküman, db_design_v2 ve database_diagram_v2 dokümanlarındaki veri modeli ile mevcut kod (`Payment.Domain`) arasındaki uyumsuzlukları ve bunları gidermek için yapılması gereken görevleri içerir.

---

## 📊 Genel Durum Özeti

| Metrik | DB Design v2 | Mevcut Kod | Fark |
|--------|--------------|------------|------|
| Toplam Tablo/Entity | 20 | 21 | +1 |
| ENUM Sayısı | 12 | 19 | +7 |
| Ana ID Tipi | UUID | Karışık (UUID + int) | ❌ |

---

## 🔴 Kritik Uyumsuzluklar

### 1. Eksik Entity'ler

| Tablo (DB Design) | Durum | Öncelik |
|-------------------|-------|---------|
| `cities` | ❌ Eksik | Yüksek |
| `transaction_details` | ❌ Eksik | Yüksek |
| `transaction_history` | ❌ Eksik | Orta |
| `cards` (tokenized) | ❌ Eksik | Orta |
| `api_logs` | ❌ Eksik | Düşük |

### 2. Fazladan Entity'ler (DB Design'da Yok)

| Entity | Mevcut Konum | Öneri |
|--------|--------------|-------|
| `Settlement` | Payment.Domain.Entities | Finance domain'e taşı veya kaldır |
| `SettlementItem` | Payment.Domain.Entities | Finance domain'e taşı veya kaldır |
| `DeadLetterMessage` | Payment.Domain.Entities | Infrastructure'a taşı |
| `Dispute` | Payment.Domain.Entities | Scope dışı, kaldır |
| `PaymentLink` | Payment.Domain.Entities | Scope dışı, kaldır |
| `WebhookOutboxMessage` | Payment.Domain.Entities | Infrastructure'a taşı |
| `InstallmentOption` | (InstallmentInfo ile birlikte) | JSONB'ye dönüştür |

---

## 📋 Görev Listesi

### BÖLÜM A: Entity Güncelleme Görevleri

#### A.1. `Transaction` Entity'si

**Dosya:** `Payment.Domain/Entities/Transaction.cs`

| Görev | Detay | Öncelik |
|-------|-------|---------|
| [ ] **A.1.1** 3D Secure alanlarını ayır | ThreeDSessionId, ThreeDInitiatedAt, ThreeDCompletedAt, Cavv, Eci, Xid, MdStatus → `TransactionDetails` entity'sine taşı | Yüksek |
| [ ] **A.1.2** Hata alanlarını ayır | ErrorCode, ErrorMessage → `TransactionDetails` entity'sine taşı | Yüksek |
| [ ] **A.1.3** DCC alanlarını gözden geçir | DccAccepted, CardholderCurrency, CardholderAmount, DccExchangeRate, DccSpreadRate, DccMarkupAmount → DB design'da yok, karar ver | Orta |
| [ ] **A.1.4** PaymentMethod alanını kaldır | DB design'da yok, PaymentType yeterli | Orta |
| [ ] **A.1.5** SubMerchantId alanını gözden geçir | DB design'da yok, parent_merchant_id ile çelişiyor olabilir | Orta |
| [ ] **A.1.6** BillingAddressId/ShippingAddressId → Buyer'a taşı | DB design'da bu FK'ler `buyers` tablosunda | Yüksek |
| [ ] **A.1.7** `bank_code` denormalize alan ekle | Rapor performansı için transactions tablosunda olmalı | Orta |
| [ ] **A.1.8** `is_3d_secure` boolean alan ekle | DB design'da var, kod tarafında yok | Orta |
| [ ] **A.1.9** `description` alanı ekle | Banka ekstresinde gösterilecek açıklama | Düşük |
| [ ] **A.1.10** `completed_at` alanı ekle | İşlem tamamlanma zamanı | Düşük |

#### A.2. `Merchant` Entity'si

**Dosya:** `Payment.Domain/Entities/Merchant.cs`

| Görev | Detay | Öncelik |
|-------|-------|---------|
| [ ] **A.2.1** `address_id` FK ekle | Embedded AddressInfo yerine Address tablosuna FK kullan | Yüksek |
| [ ] **A.2.2** `parent_merchant_id` → `ParentId` ismini koruyabilir | Uyumlu |
| [ ] **A.2.3** `legal_name` alanı ekle | Vergi levhasındaki resmi isim | Orta |
| [ ] **A.2.4** `tax_office` alanı ekle | Vergi dairesi | Orta |
| [ ] **A.2.5** `bkm_member_id` alanı ekle | BKM üye numarası (Türkiye-özel) | Orta |
| [ ] **A.2.6** `iban` alanı ekle | Mutabakat ödemeleri için | Orta |
| [ ] **A.2.7** Gereksiz alanları kaldır | `Mcc`, `Email`, `ContactPhone`, `Url`, `Settings`, `PreferredBankCode` → DB design'da yok | Yüksek |
| [ ] **A.2.8** DCC alanlarını kaldır | `DccEnabled`, `DccMarkupRate` → DB design'da yok | Orta |
| [ ] **A.2.9** Status enum'u gözden geçir | MerchantStatus enum'u → DB design'da sadece `is_active` boolean var | Orta |
| [ ] **A.2.10** `SplitRules` navigation'ı kaldır | DB design'da merchant'a bağlı değil | Düşük |

#### A.3. `Buyer` Entity'si

**Dosya:** `Payment.Domain/Entities/Buyer.cs`

| Görev | Detay | Öncelik |
|-------|-------|---------|
| [ ] **A.3.1** `Name`/`Surname` → `contact_name` olarak birleştir veya kaldır | DB design'da buyer'da isim yok, address'te var | Yüksek |
| [ ] **A.3.2** `billing_address_id` FK ekle | DB design'daki yapıya uyumlu | Yüksek |
| [ ] **A.3.3** `shipping_address_id` FK ekle | DB design'daki yapıya uyumlu | Yüksek |
| [ ] **A.3.4** `ip_address` alanı ekle (`IPAddress` tipi) | PostgreSQL inet tipi için | Yüksek |
| [ ] **A.3.5** `IdentityNumber`, `Locale` alanlarını kaldır | DB design'da yok | Orta |

#### A.4. `Address` Entity'si

**Dosya:** `Payment.Domain/Entities/Address.cs`

| Görev | Detay | Öncelik |
|-------|-------|---------|
| [ ] **A.4.1** `city_code` FK ekle | `cities` tablosuna referans | Yüksek |
| [ ] **A.4.2** Embedded `AddressInfo` yerine flat yapı kullan | `address_line`, `postal_code`, `country` alanları direkt entity'de | Yüksek |
| [ ] **A.4.3** `contact_name` alanını koruyabilir | DB design ile uyumlu | - |

#### A.5. `Connector` ve `ConnectorConfiguration` Entity'leri

**Dosya:** `Payment.Domain/Entities/Connector.cs`, `ConnectorConfiguration.cs`

| Görev | Detay | Öncelik |
|-------|-------|---------|
| [ ] **A.5.1** `ConnectorId` int → Guid `Id` | DB design UUID kullanıyor | Yüksek |
| [ ] **A.5.2** `BankId` int → Guid | Tutarlılık için | Yüksek |
| [ ] **A.5.3** `ConfigurationId` alanını kaldır | BaseEntity'deki `Id` yeterli | Orta |
| [ ] **A.5.4** `BaseUrl` alanını kaldır | DB design'da yok, extra_credentials'da olabilir | Orta |
| [ ] **A.5.5** Credential alanlarını güncelle | `api_key`, `secret_key`, `username`, `password`, `terminal_id`, `store_id` | Yüksek |
| [ ] **A.5.6** `Mode` → `connector_mode` ENUM kullan | TEST, PRODUCTION değerleri | Orta |
| [ ] **A.5.7** `SupportedFeatures` alanını kaldır | DB design'da yok | Düşük |

#### A.6. `Bank` Entity'si

**Dosya:** `Payment.Domain/Entities/Bank.cs`

| Görev | Detay | Öncelik |
|-------|-------|---------|
| [ ] **A.6.1** `BankId` int → Guid `Id` | DB design UUID kullanıyor | Yüksek |
| [ ] **A.6.2** `Code` alanını VARCHAR(10) UNIQUE olarak koru | TCMB kodu için | - |

#### A.7. `Bin` → `BinCode` Entity'si

**Dosya:** `Payment.Domain/Entities/Bin.cs`

| Görev | Detay | Öncelik |
|-------|-------|---------|
| [ ] **A.7.1** Entity adını `BinCode` olarak değiştir | DB design'da `bin_codes` | Orta |
| [ ] **A.7.2** `long` → `int` tipi | DB design INT kullanıyor (8 hane yeterli) | Düşük |
| [ ] **A.7.3** `CardBrand`/`CardType` string → ENUM | `card_brand`, `card_type`, `card_association` ENUM'ları kullan | Orta |
| [ ] **A.7.4** `bank_name` alanı ekle | DB design'da var | Düşük |
| [ ] **A.7.5** `IsTurkish` alanını kaldır | DB design'da yok | Düşük |

#### A.8. `InstallmentInfo` Entity'si

**Dosya:** `Payment.Domain/Entities/InstallmentInfo.cs`

| Görev | Detay | Öncelik |
|-------|-------|---------|
| [ ] **A.8.1** `connector_id` FK ekle | DB design'da connector'a bağlı | Yüksek |
| [ ] **A.8.2** `InstallmentOption` child entity'yi kaldır | JSONB `options` alanı kullan | Yüksek |
| [ ] **A.8.3** `BinPrefix` string → int | DB design INT kullanıyor | Orta |
| [ ] **A.8.4** `BankCode`/`BankName` alanlarını kaldır | Connector üzerinden erişilebilir | Orta |
| [ ] **A.8.5** `Force3ds` alanını kaldır | DB design'da yok | Düşük |
| [ ] **A.8.6** `card_brand` ENUM ekle | DB design'daki yapıya uyumlu | Orta |

#### A.9. `RoutingRule` Entity'si

**Dosya:** `Payment.Domain/Entities/RoutingRule.cs`

| Görev | Detay | Öncelik |
|-------|-------|---------|
| [ ] **A.9.1** `Id` Guid → int (SERIAL) | DB design'da serial PK | Yüksek |
| [ ] **A.9.2** `target_connector_config_id` FK ekle | Doğrudan connector config'e referans | Yüksek |
| [ ] **A.9.3** `fallback_connector_config_id` FK ekle | Yedek connector için | Orta |
| [ ] **A.9.4** `conditions` JSONB alanı ekle | BinNumber, MinAmount, MaxAmount → conditions içinde | Yüksek |
| [ ] **A.9.5** `priority` smallint olarak koru | Düşük numara = yüksek öncelik | - |
| [ ] **A.9.6** Gereksiz alanları kaldır | `MerchantId`, `BinNumber`, `TargetConnectorCode`, `MinAmount`, `MaxAmount`, `Currency` → conditions'a taşı | Yüksek |

#### A.10. `Refund` Entity'si

**Dosya:** `Payment.Domain/Entities/Refund.cs`

| Görev | Detay | Öncelik |
|-------|-------|---------|
| [ ] **A.10.1** `Status` → `sub_operation_status` ENUM | PENDING, SUCCESS, FAILED | Yüksek |
| [ ] **A.10.2** Mevcut `RefundStatus` enum'unu kaldır | Gereksiz olacak | Yüksek |
| [ ] **A.10.3** `Currency` alanını kaldır | Transaction'dan alınabilir | Düşük |
| [ ] **A.10.4** `CompletedAt` alanını kaldır | DB design'da yok | Düşük |

#### A.11. `Capture` Entity'si

**Dosya:** `Payment.Domain/Entities/Capture.cs`

| Görev | Detay | Öncelik |
|-------|-------|---------|
| [ ] **A.11.1** `Status` → `sub_operation_status` ENUM | PENDING, SUCCESS, FAILED | Yüksek |
| [ ] **A.11.2** Mevcut `CaptureStatus` enum'unu kaldır | Gereksiz olacak | Yüksek |
| [ ] **A.11.3** `Currency`/`Reason` alanlarını kaldır | DB design'da yok | Düşük |
| [ ] **A.11.4** `ErrorCode`/`ErrorMessage` alanlarını kaldır | DB design'da yok | Düşük |

#### A.12. `CommissionRate` Entity'si

**Dosya:** `Payment.Domain/Entities/CommissionRate.cs`

| Görev | Detay | Öncelik |
|-------|-------|---------|
| [ ] **A.12.1** İki ayrı entity oluştur | `MerchantCommissionRate` ve `BankCommissionRate` | Yüksek |
| [ ] **A.12.2** `bank_id` FK ekle | BankCommissionRate için | Yüksek |
| [ ] **A.12.3** `valid_from`/`valid_to` timestamptz ekle | Geçerlilik süresi için | Orta |
| [ ] **A.12.4** `card_brand` ENUM kullan | String yerine | Orta |
| [ ] **A.12.5** `card_type` ENUM kullan | String yerine | Orta |
| [ ] **A.12.6** `BankCode`/`Currency` alanlarını kaldır | Gereksiz olacak | Düşük |

---

### BÖLÜM B: Yeni Entity Oluşturma Görevleri

#### B.1. `City` Entity'si Oluştur

**Yeni Dosya:** `Payment.Domain/Entities/City.cs`

```csharp
public class City
{
    public string Code { get; private set; }  // PK: "34", "06"
    public string Name { get; private set; }  // "İstanbul", "Ankara"
    public string Country { get; private set; } = "TUR";
    public bool IsActive { get; private set; } = true;
}
```

| Görev | Öncelik |
|-------|---------|
| [ ] **B.1.1** Entity oluştur | Yüksek |
| [ ] **B.1.2** EF Core configuration ekle | Yüksek |
| [ ] **B.1.3** Seed data hazırla (81 il) | Orta |

#### B.2. `TransactionDetails` Entity'si Oluştur

**Yeni Dosya:** `Payment.Domain/Entities/TransactionDetails.cs`

```csharp
public class TransactionDetails
{
    public Guid TransactionId { get; private set; }  // PK, FK, 1:1 relation
    public IPAddress? IpAddress { get; private set; }  // inet tipi
    
    // Banka Referansları
    public string? ProviderTransactionId { get; private set; }
    public string? AuthCode { get; private set; }
    public string? HostReference { get; private set; }
    
    // 3D Secure
    public SecureType? SecureType { get; private set; }
    public char? MdStatus { get; private set; }
    public string? Cavv { get; private set; }
    public string? Eci { get; private set; }
    public string? Xid { get; private set; }
    public string? ThreeDsServerTransId { get; private set; }
    
    // Hata
    public string? ErrorCode { get; private set; }
    public string? ErrorMessage { get; private set; }
    
    // Metadata
    public JsonDocument? CustomData { get; private set; }
    public JsonDocument? ProviderRawResponse { get; private set; }
}
```

| Görev | Öncelik |
|-------|---------|
| [ ] **B.2.1** Entity oluştur | Yüksek |
| [ ] **B.2.2** 1:1 relation configure et | Yüksek |
| [ ] **B.2.3** Transaction'dan alanları taşı | Yüksek |

#### B.3. `TransactionHistory` Entity'si Oluştur

**Yeni Dosya:** `Payment.Domain/Entities/TransactionHistory.cs`

| Görev | Öncelik |
|-------|---------|
| [ ] **B.3.1** Entity oluştur (audit trail için) | Orta |
| [ ] **B.3.2** `previous_status`, `new_status`, `message` alanları | Orta |

#### B.4. `Card` Entity'si Oluştur (Tokenized Cards)

**Yeni Dosya:** `Payment.Domain/Entities/Card.cs`

| Görev | Öncelik |
|-------|---------|
| [ ] **B.4.1** Entity oluştur | Orta |
| [ ] **B.4.2** `buyer_id` FK, `card_token`, `last4`, `bin_number`, expiry alanları | Orta |
| [ ] **B.4.3** Card ENUM'ları kullan (association, brand, type) | Orta |

#### B.5. `ApiLog` Entity'si Oluştur

**Yeni Dosya:** `Payment.Domain/Entities/ApiLog.cs`

| Görev | Öncelik |
|-------|---------|
| [ ] **B.5.1** Entity oluştur | Düşük |
| [ ] **B.5.2** `direction`, `method`, `url`, `http_status_code`, `latency_ms` alanları | Düşük |

---

### BÖLÜM C: ENUM Güncelleme Görevleri

#### C.1. `TransactionStatus` ENUM

**Dosya:** `Payment.Domain/Enums/TransactionStatus.cs`

| Mevcut Değer | DB Design | Aksiyon |
|--------------|-----------|---------|
| Created | CREATED | ✅ Koru |
| Processing | PROCESSING | ✅ Koru |
| ThreeDInitiated | - | ❌ Kaldır (TransactionDetails'a taşı) |
| ThreeDPending | - | ❌ Kaldır |
| ThreeDCompleted | - | ❌ Kaldır |
| ThreeDFailed | - | ❌ Kaldır |
| Authorized | AUTHORIZED | ✅ Koru |
| PartiallyCaptured | - | ❌ Kaldır (iş mantığıyla hesapla) |
| Completed | COMPLETED | ✅ Koru |
| Failed | FAILED | ✅ Koru |
| Refunded | REFUNDED | ✅ Koru |
| PartiallyRefunded | - | ❌ Kaldır (iş mantığıyla hesapla) |
| Voided | - | ❌ CANCELED'a map'le |
| Canceled | CANCELED | ✅ Koru |

| Görev | Öncelik |
|-------|---------|
| [ ] **C.1.1** ThreeD* status'larını kaldır | Yüksek |
| [ ] **C.1.2** Voided → Canceled olarak birleştir | Orta |
| [ ] **C.1.3** Partially* status'larını kaldır | Orta |

#### C.2. `PaymentType` ENUM - Tam Yeniden Yazım

**Dosya:** `Payment.Domain/Enums/PaymentType.cs`

| Mevcut | DB Design | Aksiyon |
|--------|-----------|---------|
| Non3D | CARD | → CARD kullan, 3D secure `is_3d_secure` boolean ile |
| ThreeDPay | CARD | → CARD kullan |
| ThreeDHost | CARD | → CARD kullan |
| ThreeDModel | CARD | → CARD kullan |
| Recurring | - | ❌ Kaldır (ayrı alan olabilir) |
| Link | - | ❌ Kaldır |
| - | WALLET | ➕ Yeni ekle |
| - | BKM_EXPRESS | ➕ Yeni ekle |
| - | BANK_TRANSFER | ➕ Yeni ekle |

| Görev | Öncelik |
|-------|---------|
| [ ] **C.2.1** ENUM'u tamamen yeniden yaz | Yüksek |
| [ ] **C.2.2** Kullanılan yerleri güncelle | Yüksek |

#### C.3. Yeni ENUM'lar Ekle

| ENUM | Değerler | Öncelik |
|------|----------|---------|
| [ ] **C.3.1** `SecureType` | NON_3D, THREEDS_V1, THREEDS_V2 | Yüksek |
| [ ] **C.3.2** `ConnectorMode` | TEST, PRODUCTION | Yüksek |
| [ ] **C.3.3** `ApiDirection` | INBOUND, OUTBOUND | Düşük |
| [ ] **C.3.4** `HttpMethod` | GET, POST, PUT, DELETE | Düşük |
| [ ] **C.3.5** `SubOperationStatus` | PENDING, SUCCESS, FAILED | Yüksek |

#### C.4. `CardBrand` ENUM Güncelle

**Dosya:** `Payment.Domain/Enums/CardBrand.cs`

| Mevcut | DB Design | Aksiyon |
|--------|-----------|---------|
| Bonus | BONUS | ✅ |
| Axess | AXESS | ✅ |
| World | WORLD | ✅ |
| Maximum | MAXIMUM | ✅ |
| CardFinans | CARDFINANS | ✅ |
| Paraf | PARAF | ✅ |
| Advantage | ADVANTAGE | ✅ |
| Combo | - | ❌ Kaldır |
| SaglamKart | - | ❌ Kaldır |
| None | OTHER | → OTHER olarak yeniden adlandır |
| - | BANKKART | ➕ Yeni ekle |

| Görev | Öncelik |
|-------|---------|
| [ ] **C.4.1** Combo, SaglamKart kaldır | Orta |
| [ ] **C.4.2** None → OTHER yeniden adlandır | Orta |
| [ ] **C.4.3** BANKKART ekle | Orta |

#### C.5. Kaldırılacak ENUM'lar

| ENUM | Sebep | Öncelik |
|------|-------|---------|
| [ ] **C.5.1** `PaymentMethod` | DB design'da yok, PaymentType yeterli | Yüksek |
| [ ] **C.5.2** `CaptureStatus` | SubOperationStatus kullanılacak | Yüksek |
| [ ] **C.5.3** `RefundStatus` | SubOperationStatus kullanılacak | Yüksek |
| [ ] **C.5.4** `MerchantStatus` | Sadece is_active boolean olacak | Orta |
| [ ] **C.5.5** `MerchantType` | DB design'da yok | Orta |
| [ ] **C.5.6** `DisputeStatus` | Dispute entity kaldırılacak | Düşük |
| [ ] **C.5.7** `PaymentLinkStatus` | PaymentLink entity kaldırılacak | Düşük |
| [ ] **C.5.8** `ReconciliationStatus` | Settlement ile birlikte taşınacak | Düşük |
| [ ] **C.5.9** `SettlementStatus` | Settlement ile birlikte taşınacak | Düşük |
| [ ] **C.5.10** `SettlementItemType` | Settlement ile birlikte taşınacak | Düşük |
| [ ] **C.5.11** `SplitRuleType` | DB design'da yok | Düşük |

---

### BÖLÜM D: ValueObject ve Model Güncellemeleri

| Görev | Dosya | Detay | Öncelik |
|-------|-------|-------|---------|
| [ ] **D.1** AddressInfo VO'yu gözden geçir | ValueObjects/AddressInfo.cs | Address entity'si ile çakışıyor, birini kaldır | Yüksek |
| [ ] **D.2** SplitRule VO'yu kaldır | - | DB design'da merchant'a bağlı split rule yok | Orta |

---

### BÖLÜM E: Entity Kaldırma/Taşıma Görevleri

| Görev | Entity | Aksiyon | Öncelik |
|-------|--------|---------|---------|
| [ ] **E.1** Settlement | Settlement.cs | Finance bounded context'e taşı | Düşük |
| [ ] **E.2** SettlementItem | SettlementItem.cs | Finance bounded context'e taşı | Düşük |
| [ ] **E.3** DeadLetterMessage | DeadLetterMessage.cs | Infrastructure'a taşı | Düşük |
| [ ] **E.4** WebhookOutboxMessage | WebhookOutboxMessage.cs | Infrastructure'a taşı | Düşük |
| [ ] **E.5** Dispute | Dispute.cs | Scope dışı - kaldır | Düşük |
| [ ] **E.6** PaymentLink | PaymentLink.cs | Scope dışı - kaldır | Düşük |

---

### BÖLÜM F: EF Core Configuration Güncellemeleri

| Görev | Etkilenen Dosyalar | Öncelik |
|-------|-------------------|---------|
| [ ] **F.1** PostgreSQL ENUM destekleri | Tüm config dosyaları | Yüksek |
| [ ] **F.2** inet tipi için IPAddress mapping | TransactionDetails, Buyer | Yüksek |
| [ ] **F.3** JSONB tipi için JsonDocument/string mapping | conditions, options, extra_credentials | Yüksek |
| [ ] **F.4** timestamptz tipi | Tüm DateTime alanları | Orta |
| [ ] **F.5** varchar uzunluk kısıtlamaları | Tüm string alanlar | Orta |
| [ ] **F.6** Decimal precision (19,4) ve (8,4) | Amount, Commission alanları | Orta |

---

### BÖLÜM G: Contract/DTO Güncellemeleri

| Görev | Detay | Öncelik |
|-------|-------|---------|
| [ ] **G.1** Request DTO'larını güncelle | Entity değişikliklerine uyumlu hale getir | Sonra |
| [ ] **G.2** Response DTO'larını güncelle | Yeni alanları ekle, kaldırılanları çıkar | Sonra |
| [ ] **G.3** Mapping profilleri güncelle | AutoMapper/manual mapping güncellemeleri | Sonra |

---

## 📌 Önerilen Uygulama Sırası

1. **Faz 1 - Temel Yapı (Öncelik: Yüksek)**
   - [ ] ENUM'ları güncelle (C.1, C.2, C.3, C.4, C.5)
   - [ ] City entity oluştur (B.1)
   - [ ] TransactionDetails entity oluştur (B.2)
   - [ ] Address entity'yi düzelt (A.4)

2. **Faz 2 - Core Entity'ler (Öncelik: Yüksek)**
   - [ ] Transaction entity'yi güncelle (A.1)
   - [ ] Merchant entity'yi güncelle (A.2)
   - [ ] Buyer entity'yi güncelle (A.3)

3. **Faz 3 - Configuration Entity'leri (Öncelik: Yüksek)**
   - [ ] Connector/ConnectorConfiguration güncelle (A.5)
   - [ ] Bank entity güncelle (A.6)
   - [ ] RoutingRule güncelle (A.9)

4. **Faz 4 - Yan Entity'ler (Öncelik: Orta)**
   - [ ] Refund/Capture güncelle (A.10, A.11)
   - [ ] InstallmentInfo güncelle (A.8)
   - [ ] CommissionRate → iki entity'ye böl (A.12)
   - [ ] Bin → BinCode güncelle (A.7)

5. **Faz 5 - Cleanup (Öncelik: Düşük)**
   - [ ] Gereksiz entity'leri kaldır/taşı (E.1-E.6)
   - [ ] Card entity oluştur (B.4)
   - [ ] TransactionHistory entity oluştur (B.3)
   - [ ] ApiLog entity oluştur (B.5)

6. **Faz 6 - Contract/DTO**
   - [ ] Tüm DTO'ları güncelle (G.1-G.3)

---

## ⚠️ Önemli Notlar

> [!CAUTION]
> **Breaking Changes**: Bu görevlerin çoğu **veritabanı şemasını değiştirir**. Migration stratejisi planlanmalı.

> [!WARNING]  
> **API Contract**: Entity değişiklikleri **API response'larını etkileyebilir**. Breaking change oluşturabilir.

> [!IMPORTANT]
> **Transaction Tablosu**: `transaction_details` ayrımı **mevcut verilerin taşınmasını** gerektirir.

> [!TIP]
> **Aşamalı Uygulama**: Her fazı ayrı PR olarak uygulayıp, aralarında test yapmak önerilir.

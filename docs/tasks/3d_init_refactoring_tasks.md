# 3D-Init Endpoint SOLID Refactoring Görevleri

> **Referans Dokümanlar:**
> - [ai_rule.md](../rules/ai_rule.md)
> - [DATABASE_CONVENTIONS.md](../DATABASE_CONVENTIONS.md)
> - [data_model_alignment_tasks.md](./data_model_alignment_tasks.md)
>
> **Tarih:** 2026-01-04

Bu doküman, `3d-init` endpoint'inin (`Init3DPaymentAsync`) non-3d ödeme akışı (`ProcessPaymentAsync`) ile SOLID prensipler doğrultusunda hizalanması için yapılması gereken görevleri içerir.

---

## 📊 Mevcut Durum Analizi

### ✅ İyi Uygulanan SOLID Prensipler

Her iki akışta da **aynı merkezi servisler** kullanılıyor (DRY prensibi uygulanmış):

| Servis | Kullanım | Kod Lokasyonu |
|--------|----------|---------------|
| `IMerchantContextService` | Merchant validation (SRP) | Line 73, 561 |
| `ICardService` | Card creation & masking (SRP) | Line 89-101, 577-589 |
| `IConnectorSelectionService` | Connector routing (SRP) | Line 105-119, 593-607 |
| `ITransactionBuilderService` | Transaction build (Builder Pattern) | Line 122-130, 610-618 |
| `IBuyerManagementService` | Buyer & address management (SRP) | Line 133-143, 621-631 |

**Sonuç:** Payment.Infrastructure/Services altındaki tüm servisler zaten SOLID prensiplerine uygun ve her iki akış tarafından paylaşılıyor. ✅

---

## 📝 Request Model Karşılaştırması

### Contract Model Hiyerarşisi

#### `PaymentContractRequest` (Base Class)
**Dosya:** `src/Payment.Contract/V1/Payments/PaymentContractRequest.cs`

Base request modeli tüm ödeme tipleri için ortak alanları içeriyor:

| Alan | Tip | Açıklama |
|------|-----|----------|
| `MerchantId` | string | Üye işyeri ID (zorunlu) |
| `Amount` | Money | Tutar ve para birimi |
| `Installment` | short | Taksit sayısı (1 = peşin) |
| `Card` | CardInfo? | Kart bilgileri (nullable) |
| `Buyer` | BuyerDto? | Alıcı bilgileri (nullable) |
| `BillingAddress` | AddressInfo? | Fatura adresi (nullable) |
| `ShippingAddress` | AddressInfo? | Teslimat adresi (nullable) |
| `ExternalId` | string? | Merchant'ın kendi referansı |
| `BasketId` | string? | Sepet ID |
| `BasketItems` | List<BasketItemDto>? | Sepet kalemleri |
| `Description` | string? | Açıklama |
| `Locale` | string? | Dil (tr, en, vb.) |
| `Metadata` | Dictionary<string, string>? | Ek meta veriler |

**Nested Types:**
- `CardInfo`: `Number`, `HolderName`, `ExpireMonth`, `ExpireYear`, `Cvv`
- `BuyerDto`: `Id`, `Name`, `Surname`, `IdentityNumber`, `Email`, `Phone`, `IpAddress`
- `AddressInfo`: `ContactName`, `City`, `Country`, `Address`, `PostalCode`
- `BasketItemDto`: `Id`, `Name`, `Quantity`, `Price` (decimal)

#### `Init3DPaymentRequest` (3D Secure İçin Türetilmiş)
**Dosya:** `src/Payment.Contract/V1/Payments/Init3DPaymentRequest.cs`

```csharp
public class Init3DPaymentRequest : PaymentContractRequest
{
    public string CallbackUrl { get; set; } = string.Empty;
    public string? CancelUrl { get; set; }
}
```

✅ **Tasarım Doğru**: `PaymentContractRequest`'ten inherit ediyor, sadece 3D Secure'a özgü alanları ekliyor.

**3D Secure'a Özgü Alanlar:**
- `CallbackUrl`: Banka 3DS sayfasından dönüş URL'i (zorunlu)
- `CancelUrl`: Kullanıcı iptal ederse dönüş URL'i (opsiyonel)

### Domain Model Karşılaştırması

#### `DomainModel.PaymentRequest` vs. `ContractV1.PaymentContractRequest`

| Contract Alanı | Domain Alanı | Mapping Durumu |
|----------------|--------------|----------------|
| `MerchantId` | `MerchantId` | ✅ Direkt kopyalama |
| `Amount` | `Amount` | ✅ Money VO (aynı tip) |
| `Installment` | `Installment` | ✅ Direkt kopyalama |
| `Card` (CardInfo) | `Card` (CardInfo) | ⚠️ **Manuel mapping gerekli** (nested object) |
| `Buyer` (BuyerDto) | `Buyer` (BuyerInfo) | ⚠️ **Manuel mapping gerekli** (farklı isim: Dto vs Info) |
| `BillingAddress` (AddressInfo) | `BillingAddress` (AddressInfo) | ⚠️ **Manuel mapping gerekli** (nested object) |
| `ShippingAddress` (AddressInfo) | `ShippingAddress` (AddressInfo) | ⚠️ **Manuel mapping gerekli** (nested object) |
| `ExternalId` | `ExternalId` | ✅ Direkt kopyalama |
| `BasketId` | `BasketId` | ✅ Direkt kopyalama |
| `BasketItems` (List<BasketItemDto>) | `BasketItems` (List<BasketItemInfo>) | ⚠️ **Manuel mapping gerekli** (farklı isim: Dto vs Info) |
| `Description` | `Description` | ✅ Direkt kopyalama |
| `Metadata` | `Metadata` | ✅ Direkt kopyalama |
| - | `TransactionId` | ➕ **Domain tarafında ekleniyor** (service tarafından) |

**Önemli Notlar:**
1. Domain model `TransactionId` alanına sahip (contract'ta yok, service tarafından ekleniyor)
2. Contract'ta `BuyerDto`, domain'de `BuyerInfo` — isim farkı nedeniyle manuel mapping gerekli
3. Nested objeler (Card, Buyer, Address, BasketItems) her zaman manuel mapping gerektirir

### Mevcut Mapping Durumu

#### `ProcessPaymentAsync` (Non-3D)
**Durum:** ✅ Mapping mevcut ama **manuel** (lines 156-207)

```csharp
var domainRequest = new DomainModel.PaymentRequest
{
    TransactionId = transaction.Id.ToString(),
    MerchantId = request.MerchantId,
    Amount = request.Amount,
    Installment = request.Installment,
    Card = request.Card != null ? new DomainModel.CardInfo { ... } : new DomainModel.CardInfo(),
    Buyer = request.Buyer != null ? new DomainModel.BuyerInfo { ... } : null,
    BillingAddress = request.BillingAddress != null ? new DomainModel.AddressInfo { ... } : null,
    ShippingAddress = request.ShippingAddress != null ? new DomainModel.AddressInfo { ... } : null,
    BasketItems = request.BasketItems?.Select(i => new DomainModel.BasketItemInfo { ... }).ToList(),
    // ...
};
```

**Problem:** 50+ satır manuel mapping, PaymentService içinde (SRP ihlali).

#### `Init3DPaymentAsync` (3D Secure)
**Durum:** ❌ Mapping **eksik** — kart bilgisi direkt contract modeli olarak geçiliyor

```csharp
var initRequest = new ContractV1.InitThreeDSecureRequest
{
    CallbackUrl = request.CallbackUrl,
    CancelUrl = request.CancelUrl,
    Card = request.Card // ⚠️ Contract model direkt geçiliyor (domain modele map edilmiyor)
};
return await InitThreeDSecureAsync(transaction.Id, initRequest, ct);
```

**Problem:** `InitThreeDSecureAsync` içinde mapping tekrar yapılıyor (lines 452-460) — **DRY ihlali**.

### Sonuç ve Öneriler

| Akış | Request Model | Mapping Durumu | Sorun |
|------|---------------|----------------|-------|
| **Non-3D** (`ProcessPaymentAsync`) | `PaymentContractRequest` | Manuel mapping mevcut (156-207) | SRP ihlali, PaymentService içinde |
| **3D** (`Init3DPaymentAsync`) | `Init3DPaymentRequest` (inherits base) | Eksik mapping, kart contract olarak geçiliyor | DRY ihlali, `InitThreeDSecureAsync` içinde tekrar mapping |

**Çözüm:**
1. `IPaymentRequestMapper` servisi yaratılmalı
2. Her iki akış da **aynı mapper'ı** kullanmalı
3. `Init3DPaymentRequest` base class'tan inherit ettiği için, base mapping metodu kullanılabilir
4. 3D-specific alanlar (CallbackUrl/CancelUrl) ayrıca handle edilebilir

---

## ❌ Tespit Edilen SOLID İhlalleri ve Kod Tekrarları

### 1. **Contract → Domain Model Mapping Tekrarı (DRY İhlali)**

#### Sorun:
`ProcessPaymentAsync` metodunda **156-207 satırları** arasında `PaymentContractRequest` → `PaymentRequest` (domain model) mapping yapılıyor:

```csharp
var domainRequest = new DomainModel.PaymentRequest
{
    TransactionId = transaction.Id.ToString(),
    MerchantId = request.MerchantId,
    Amount = request.Amount,
    Installment = request.Installment,
    Card = ...,
    Buyer = ...,
    BillingAddress = ...,
    ShippingAddress = ...,
    // ... 50+ satır mapping
};
```

**Ancak**, `Init3DPaymentAsync` metodunda bu mapping **YOK**. Bunun yerine, kart bilgisi direkt olarak `InitThreeDSecureAsync`'a geçiliyor (line 641-646).

#### Neden SOLID İhlali?
- **Single Responsibility Principle (SRP)**: PaymentService içinde manuel mapping yapılıyor
- **Don't Repeat Yourself (DRY)**: Aynı mapping logic'i iki yerde olması gerekiyor ama yok
- **Open/Closed Principle (OCP)**: Yeni bir alan eklendiğinde her iki yerde de güncelleme gerekiyor

#### Çözüm:
**Ayrı bir mapping servisi** yaratılmalı:

```csharp
public interface IPaymentRequestMapper
{
    DomainModel.PaymentRequest MapToDomain(
        ContractV1.PaymentContractRequest request,
        Transaction transaction);

    DomainModel.CardInfo MapCardToDomain(ContractV1.CardInfo card);
    DomainModel.BuyerInfo? MapBuyerToDomain(ContractV1.BuyerDto? buyer);
    DomainModel.AddressInfo? MapAddressToDomain(ContractV1.AddressInfo? address);
}
```

---

### 2. **InitThreeDSecureRequest Oluşturma İkinci Kez Yapılıyor**

#### Sorun:
`Init3DPaymentAsync` metodunda (line 641-646):

```csharp
var initRequest = new ContractV1.InitThreeDSecureRequest
{
    CallbackUrl = request.CallbackUrl,
    CancelUrl = request.CancelUrl,
    Card = request.Card // ⚠️ Contract model direkt geçiliyor
};

return await InitThreeDSecureAsync(transaction.Id, initRequest, ct);
```

**İki problem:**
1. `InitThreeDSecureRequest` ikinci kez oluşturuluyor
2. Kart bilgisi **contract model** olarak geçiliyor, **domain model** değil

#### Domain Model Mapping Eksikliği:
`InitThreeDSecureAsync` içinde (line 452-460) kart bilgisi **contract'tan domain'e** map ediliyor:

```csharp
Card = request.Card != null ? new DomainModel.CardInfo
{
    HolderName = request.Card.HolderName,
    Number = request.Card.Number,
    // ... manual mapping
} : null
```

Bu mapping hem `ProcessPaymentAsync`'da (line 162-169) hem de `InitThreeDSecureAsync`'da (line 452-460) **iki kez** yapılıyor — DRY ihlali!

#### Çözüm:
Kart mapping'i merkezi servise taşınmalı (yukarıdaki `IPaymentRequestMapper.MapCardToDomain`).

---

### 3. **Response Model Tutarsızlığı**

#### Sorun:
- `ProcessPaymentAsync` → döner: `PaymentResponse` (zengin, line 310-346)
- `Init3DPaymentAsync` → döner: `InitThreeDSecureResponse` (sadece 3DS, line 534-542)

**Tutarsızlık:**
İki endpoint de aslında "ödeme başlat" işlemi yapıyor, ancak response modelleri çok farklı.

#### Analiz:
✅ **Bu durum kabul edilebilir** çünkü:
- `v1/payment` → Ödeme sonuç bilgisi döner (success/fail + card info + amounts)
- `3d-init` → Sadece 3DS HTML/Redirect döner (kullanıcı banka sayfasına yönlendirilir)

**Ancak:** `Init3DPaymentAsync` response'unda `TransactionId` eksik. Non-3d'de `PaymentResponse.TransactionId` dönerken, 3d-init'te sadece `ThreeDSessionId` dönüyor.

#### Öneri:
`InitThreeDSecureResponse` modeline `TransactionId` alanı eklenmeli (backward compatible).

---

### 4. **İç İçe Method Call (Nested Call Anti-Pattern)**

#### Sorun:
`Init3DPaymentAsync` içinde (line 648):

```csharp
return await InitThreeDSecureAsync(transaction.Id, initRequest, ct);
```

**Akış:**
```
Init3DPaymentAsync
  └─> Transaction oluştur
  └─> InitThreeDSecureAsync çağır
       └─> Transaction'ı tekrar oku (line 403)
       └─> Connector'ı tekrar oku (line 427)
       └─> 3DS init yap
```

#### Neden Anti-Pattern?
- `Init3DPaymentAsync` transaction'ı yeni oluşturdu (line 636)
- Hemen sonra `InitThreeDSecureAsync` onu DB'den **tekrar okuyor** (line 403) — **gereksiz query**
- ConnectorConfig zaten elimizde (line 607), ama `InitThreeDSecureAsync` **tekrar okuyor** (line 427) — **N+1 query**

#### Çözüm:
`InitThreeDSecureAsync`'ın bir overload'ı olmalı:

```csharp
// Mevcut - public API için
Task<Result<InitThreeDSecureResponse>> InitThreeDSecureAsync(
    Guid transactionId,
    InitThreeDSecureRequest request,
    CancellationToken ct);

// Yeni - private/internal, Init3DPaymentAsync için
Task<Result<InitThreeDSecureResponse>> InitThreeDSecureAsync(
    Transaction transaction,           // ✅ Zaten elimizde
    ConnectorConfiguration connectorConfig, // ✅ Zaten elimizde
    InitThreeDSecureRequest request,
    CancellationToken ct);
```

---

## 📋 Görev Listesi

### BÖLÜM A: Mapper Servisi Oluştur (DRY + SRP)

#### A.1. IPaymentRequestMapper Interface Oluştur

**Dosya:** `src/Payment.Application/Interfaces/IPaymentRequestMapper.cs`

- [ ] **A.1.1** Interface oluştur
- [ ] **A.1.2** `MapToDomain(PaymentContractRequest, Transaction)` metodu ekle
- [ ] **A.1.3** `MapCardToDomain(CardInfo)` metodu ekle
- [ ] **A.1.4** `MapBuyerToDomain(BuyerDto?)` metodu ekle
- [ ] **A.1.5** `MapAddressToDomain(AddressInfo?)` metodu ekle
- [ ] **A.1.6** `MapBasketItemsToDomain(List<BasketItemDto>?, Money)` metodu ekle

**Öncelik:** Yüksek

---

#### A.2. PaymentRequestMapper Implementation Oluştur

**Dosya:** `src/Payment.Infrastructure/Services/PaymentRequestMapper.cs`

- [ ] **A.2.1** Sınıf oluştur ve interface'i implement et
- [ ] **A.2.2** Constructor'a dependency injection ekle (eğer gerekiyorsa)
- [ ] **A.2.3** `MapToDomain` metodunu implement et (PaymentService:156-207'den kopyala)
- [ ] **A.2.4** `MapCardToDomain` metodunu implement et (PaymentService:162-169'dan kopyala)
- [ ] **A.2.5** `MapBuyerToDomain` metodunu implement et (PaymentService:170-179'dan kopyala)
- [ ] **A.2.6** `MapAddressToDomain` metodunu implement et (PaymentService:180-195'ten kopyala)
- [ ] **A.2.7** `MapBasketItemsToDomain` metodunu implement et (PaymentService:199-205'ten kopyala)

**Öncelik:** Yüksek

---

#### A.3. DependencyInjection.cs'de Kayıt

**Dosya:** `src/Payment.Infrastructure/DependencyInjection.cs`

- [ ] **A.3.1** `services.AddScoped<IPaymentRequestMapper, PaymentRequestMapper>();` ekle

**Öncelik:** Yüksek

---

### BÖLÜM B: PaymentService Refactoring

#### B.1. ProcessPaymentAsync Metodunu Güncelle

**Dosya:** `src/Payment.Infrastructure/Services/PaymentService.cs`

- [ ] **B.1.1** Constructor'a `IPaymentRequestMapper _requestMapper` dependency ekle
- [ ] **B.1.2** Line 156-207 arasındaki manuel mapping'i kaldır
- [ ] **B.1.3** Yerine şunu kullan:
  ```csharp
  var domainRequest = _requestMapper.MapToDomain(request, transaction);
  ```

**Öncelik:** Yüksek

---

#### B.2. Init3DPaymentAsync Metodunu Güncelle

**Dosya:** `src/Payment.Infrastructure/Services/PaymentService.cs`

**Değişiklikler:**

- [ ] **B.2.1** Line 641-646'daki `initRequest` oluşturmayı kaldır
- [ ] **B.2.2** Domain model mapping ekle:
  ```csharp
  var domainCardInfo = _requestMapper.MapCardToDomain(request.Card);
  ```
- [ ] **B.2.3** `InitThreeDSecureAsync` çağrısını değiştir:
  ```csharp
  // Eski:
  return await InitThreeDSecureAsync(transaction.Id, initRequest, ct);

  // Yeni (private overload kullan):
  return await InitThreeDSecureInternalAsync(
      transaction,
      connectorConfig, // Zaten elimizde (line 607)
      domainCardInfo,
      request.CallbackUrl,
      request.CancelUrl,
      ct);
  ```

**Öncelik:** Yüksek

---

#### B.3. InitThreeDSecureAsync İçin Private Overload Ekle

**Dosya:** `src/Payment.Infrastructure/Services/PaymentService.cs`

**Yeni metod:**

```csharp
// Public - Controller/API için
public async Task<Result<InitThreeDSecureResponse>> InitThreeDSecureAsync(
    Guid transactionId,
    InitThreeDSecureRequest request,
    CancellationToken ct = default)
{
    // 1. Transaction'ı oku
    var transaction = await _transactionRepository.GetByIdAsync(transactionId, ct);

    // 2. ConnectorConfig'i oku
    var connectorConfig = await _connectorConfigRepository.GetByIdAsync(
        transaction.ConnectorConfigId, ct);

    // 3. Card mapping
    var domainCardInfo = _requestMapper.MapCardToDomain(request.Card);

    // 4. Private overload'a yönlendir
    return await InitThreeDSecureInternalAsync(
        transaction,
        connectorConfig,
        domainCardInfo,
        request.CallbackUrl,
        request.CancelUrl,
        ct);
}

// Private - Init3DPaymentAsync için
private async Task<Result<InitThreeDSecureResponse>> InitThreeDSecureInternalAsync(
    Transaction transaction,
    ConnectorConfiguration connectorConfig,
    DomainModel.CardInfo? cardInfo,
    string callbackUrl,
    string? cancelUrl,
    CancellationToken ct = default)
{
    // Mevcut InitThreeDSecureAsync logic buraya taşınacak
    // Ancak transaction/connectorConfig DB'den okunmayacak (zaten parametre)
}
```

**Görevler:**

- [ ] **B.3.1** `InitThreeDSecureInternalAsync` private metodunu oluştur
- [ ] **B.3.2** Mevcut `InitThreeDSecureAsync` (line 395-552) logic'ini internal'a taşı
- [ ] **B.3.3** Internal metottan transaction/connectorConfig read'leri kaldır (parametre olarak alınıyor)
- [ ] **B.3.4** Public `InitThreeDSecureAsync` metodunu basitleştir (yukarıdaki gibi)
- [ ] **B.3.5** Card mapping'i `_requestMapper.MapCardToDomain()` kullanarak yap (line 452-460'ı kaldır)

**Öncelik:** Yüksek

---

### BÖLÜM C: Response Model İyileştirmesi

#### C.1. InitThreeDSecureResponse Modeline TransactionId Ekle

**Dosya:** `src/Payment.Contract/V1/Payments/InitThreeDSecureResponse.cs`

- [ ] **C.1.1** `public Guid TransactionId { get; set; }` property ekle
- [ ] **C.1.2** PaymentService:534-542'deki response'a TransactionId'yi ekle:
  ```csharp
  return Result<InitThreeDSecureResponse>.Success(new InitThreeDSecureResponse
  {
      Success = true,
      TransactionId = transaction.Id, // ✅ Yeni alan
      ThreeDSessionId = threeDSessionId,
      Method = resultData.Response.Method.ToString(),
      RedirectUrl = resultData.Response.RedirectUrl,
      HtmlContent = resultData.Response.HtmlContent,
      ExpiresAt = expiresAt
  });
  ```

**Öncelik:** Orta (Backward compatible - breaking değil)

---

### BÖLÜM D: Request Modeli Tutarlılığı

#### D.1. Init3DPaymentRequest İnceleme

**Dosya:** `src/Payment.Contract/V1/Payments/Init3DPaymentRequest.cs`

**Mevcut:**
```csharp
public class Init3DPaymentRequest : PaymentContractRequest
{
    public string CallbackUrl { get; set; } = string.Empty;
    public string? CancelUrl { get; set; }
}
```

**Analiz:**
✅ Model tutarlı - `PaymentContractRequest`'ten inherit ediyor.
✅ `CallbackUrl` ve `CancelUrl` sadece 3D için gerekli.

**Öneri:**
- [ ] **D.1.1** Validation kurallarını kontrol et (`Init3DPaymentRequest` validator var mı?)
- [ ] **D.1.2** `CallbackUrl` required olmalı (zaten `= string.Empty` ama validator'da enforce edilmeli)

**Öncelik:** Düşük

---

### BÖLÜM E: Test Coverage

#### E.1. Unit Test Güncellemeleri

- [ ] **E.1.1** `PaymentRequestMapperTests` sınıfı oluştur
- [ ] **E.1.2** `MapToDomain` için test senaryoları yaz
- [ ] **E.1.3** `MapCardToDomain` için test senaryoları yaz
- [ ] **E.1.4** `ProcessPaymentAsync` testlerini güncelle (mapper mock kullan)
- [ ] **E.1.5** `Init3DPaymentAsync` testlerini güncelle (mapper mock kullan)

**Öncelik:** Orta

---

#### E.2. Integration Test Senaryoları

- [ ] **E.2.1** Non-3D ve 3D-init akışlarının mapper'ı aynı şekilde kullandığını doğrula
- [ ] **E.2.2** `InitThreeDSecureInternalAsync` overload'ının N+1 query'yi çözdüğünü doğrula

**Öncelik:** Orta

---

## 🎯 Beklenen Faydalar

### 1. SOLID Prensiplere Uyum
- **Single Responsibility**: Mapping logic ayrı bir serviste
- **DRY (Don't Repeat Yourself)**: Contract→Domain mapping tek yerde
- **Open/Closed**: Yeni alan eklerken sadece mapper güncellenecek

### 2. Performans İyileştirmesi
- **N+1 Query Çözümü**: `Init3DPaymentAsync` → `InitThreeDSecureInternalAsync` akışında gereksiz DB okumaları yok
- **Daha Az Round-Trip**: Transaction ve ConnectorConfig zaten elimizde, tekrar okumaya gerek yok

### 3. Bakım Kolaylığı
- Yeni bir alan eklendiğinde sadece mapper güncellenecek
- ProcessPaymentAsync ve Init3DPaymentAsync aynı mapper'ı kullanacak, tutarlılık garantisi

### 4. Test Edilebilirlik
- Mapper ayrı bir servis olduğu için bağımsız test edilebilir
- Mock yapılabilir, integration testleri daha kolay

---

## 📊 Etki Analizi

| Alan | Etki | Risk Seviyesi |
|------|------|---------------|
| **PaymentService** | Refactoring gerekli | 🟡 Orta |
| **Contract Models** | Response'a alan ekleme | 🟢 Düşük (Backward Compatible) |
| **Database** | Etkilenmez | 🟢 Yok |
| **API Endpoints** | Etkilenmez | 🟢 Yok |
| **Tests** | Güncelleme gerekli | 🟡 Orta |

---

## 📌 Önerilen Uygulama Sırası

1. **Faz 1 - Mapper Servisi (A.1, A.2, A.3)**
   - [ ] Interface ve implementation oluştur
   - [ ] DI'ye kaydet
   - [ ] Unit testler yaz

2. **Faz 2 - ProcessPaymentAsync Refactoring (B.1)**
   - [ ] Mapper'ı kullan
   - [ ] Testleri güncelle
   - [ ] Integration test çalıştır

3. **Faz 3 - Init3DPaymentAsync Refactoring (B.2, B.3)**
   - [ ] Private overload ekle
   - [ ] Mapper'ı kullan
   - [ ] N+1 query'yi çöz
   - [ ] Testleri güncelle

4. **Faz 4 - Response İyileştirmesi (C.1)**
   - [ ] TransactionId ekle
   - [ ] Integration test

5. **Faz 5 - Cleanup (D.1, E.1, E.2)**
   - [ ] Validator kontrolü
   - [ ] Test coverage tamamla

---

## ⚠️ Önemli Notlar

> [!IMPORTANT]
> **Breaking Changes**: Response modeline alan ekleme **backward compatible**'dır. Eski client'lar çalışmaya devam eder.

> [!TIP]
> **Performance Gain**: `Init3DPaymentAsync` → `InitThreeDSecureInternalAsync` değişikliği **2 gereksiz DB query'yi** ortadan kaldıracak.

> [!CAUTION]
> **Test Coverage**: Mapper servisi eklendikten sonra **tüm payment testleri** güncellenmelidir (mock kullanımı).

---

## 📚 İlgili Dosyalar

| Kategori | Dosya Yolu | Etki |
|----------|-----------|------|
| **Service** | `src/Payment.Infrastructure/Services/PaymentService.cs` | Refactor (Major) |
| **Mapper (Yeni)** | `src/Payment.Infrastructure/Services/PaymentRequestMapper.cs` | Yeni Dosya |
| **Interface (Yeni)** | `src/Payment.Application/Interfaces/IPaymentRequestMapper.cs` | Yeni Dosya |
| **Response** | `src/Payment.Contract/V1/Payments/InitThreeDSecureResponse.cs` | Alan ekleme |
| **DI** | `src/Payment.Infrastructure/DependencyInjection.cs` | Servis kaydı |
| **Tests** | `tests/Payment.Infrastructure.Tests/Services/PaymentServiceTests.cs` | Güncelle |
| **Tests (Yeni)** | `tests/Payment.Infrastructure.Tests/Services/PaymentRequestMapperTests.cs` | Yeni Dosya |

---

## ✅ Tamamlanma Kriterleri

- [ ] Tüm mapping logic'i `PaymentRequestMapper` servisinde
- [ ] `ProcessPaymentAsync` ve `Init3DPaymentAsync` aynı mapper'ı kullanıyor
- [ ] `Init3DPaymentAsync` → `InitThreeDSecureInternalAsync` akışı N+1 query içermiyor
- [ ] `InitThreeDSecureResponse.TransactionId` alanı eklendi
- [ ] Unit testler %100 coverage
- [ ] Integration testler başarılı
- [ ] Mevcut API contract'ı korunuyor (backward compatible)

# Sanal POS Test Senaryoları (Nestpay) ve İlerleme Takibi

Bu belge, Nestpay entegrasyonu ve yan servislerin test senaryolarını içerir. Tamamlanan maddeleri işaretleyerek ilerlemeyi takip edebilirsiniz.

## 1. Ödeme Destek Servisleri (Payment Support Services)

Bu servisler, ödeme işlemi başlamadan önce arayüzü besleyen veya işlem sırasında doğrulama yapan yardımcı servislerdir. "Ödeme dışı" değil, "ödeme öncesi/yanı" servislerdir.

### 1.1. BIN Servisi (BinService)
Kartın ilk 6-8 hanesinden hangi bankaya ait olduğunu ve özelliklerini (Kredi/Banka, Ticari vb.) bulur.
- [x] **Başarılı BIN Sorgusu**: Geçerli bir BIN (örn: 555555) ile banka bilgisinin dönmesi.
- [x] **Geçersiz BIN**: Hatalı format veya bulunamayan BIN kontrolü.
- [x] **Önbellek (Cache) Kontrolü**: Aynı BIN sorgusunun veritabanına gitmeden cache'den gelmesi.

### 1.2. Taksit Servisi (InstallmentService)
Kartın BIN numarası ve tutara göre taksit seçeneklerini ve komisyonlu fiyatları hesaplar.
- [x] **Taksit Listeleme**: Geçerli BIN ve Tutar için taksit tablosunun dönmesi.
- [x] **Kart Tipi Kontrolü**: Ticari karta taksit, banka kartına tek çekim gibi kuralların doğrulanması.
- [x] **Komisyon Hesaplama**: Tutarın taksitli fiyata komisyon oranına göre doğru yansıması.

### 1.3. Üye İşyeri Servisi (MerchantContextService)
İşlemi yapan müşterinin (üye işyerinin) sistemde yetkili ve aktif olup olmadığını doğrular.
- [x] **Geçerli Merchant**: Aktif bir üye işyeri ile sorgulama.
- [x] **Pasif/Geçersiz Merchant**: Pasif veya olmayan bir işyeri ile işlemin reddedilmesi.

## 2. 3D Olmayan (Non-3D) Ödeme Senaryoları

- [x] **2.1. Başarılı Ödeme (Auth)**
  - Geçerli kart bilgileriyle `ProcessPaymentAsync` isteği.
  - Beklenen: `IsSuccess: true`, `AuthCode` dolu, `Approved`.

- [x] **2.2. Başarısız Ödeme (Yetersiz Bakiye)**
  - Limit yetersiz kart ile işlem.
  - Beklenen: `IsSuccess: false`, Hata kodu: `INSUFFICIENT_FUNDS`.

- [x] **2.3. Başarısız Ödeme (Geçersiz Kart)**
  - Geçersiz kart no/son kullanma tarihi.
  - Beklenen: `IsSuccess: false`.

## 3. 3D Secure Ödeme Senaryoları

- [x] **3.1. 3D Secure Başlatma (Başarılı)**
  - `Initialize3DSecureAsync` isteği.
  - Beklenen: HTML içeriği veya Yönlendirme URL'si döner.

- [x] **3.2. 3D Secure Callback Doğrulaması**
  - Simüle edilmiş `mdStatus="1"` callback'i.
  - Beklenen: `Verify3DSecureCallbackAsync` -> `IsValid: true`.

- [x] **3.3. 3D Secure Tamamlama (Auth)**
  - 3D Init -> Callback -> `Complete3DSecureAsync`.
  - Beklenen: Ödeme onaylanır (`IsSuccess: true`).

- [x] **3.4. 3D Secure Hatası (Geçersiz Hash/Durum)**
  - `mdStatus="0"` veya hatalı hash.
  - Beklenen: `Verify3DSecureCallbackAsync` -> `IsValid: false`.

## 4. Ön Provizyon (PreAuth) ve Kapama (Capture)

- [x] **4.1. Başarılı Ön Provizyon (PreAuth)**
  - `ProcessPreAuthAsync` isteği.
  - Beklenen: İşlem başarılı, Tipi: `PreAuth`.

- [x] **4.2. Başarılı Kapama (Tam Tutar)**
  - Başarılı PreAuth sonrası `ProcessCaptureAsync`.
  - Beklenen: İşlem başarılı.

- [x] **4.3. Başarılı Kapama (Kısmi Tutar)**
  - PreAuth (100 TL) -> Capture (50 TL).
  - Beklenen: İşlem başarılı.

## 5. İptal (Void) Senaryoları

- [x] **5.1. Başarılı Satış İptali**
  - Auth işlemi sonrası `ProcessVoidAsync`.
  - Beklenen: İşlem iptal edilir.

- [x] **5.2. PreAuth İptali**
  - PreAuth işlemi sonrası `ProcessVoidAsync`.
  - Beklenen: Blokaj kaldırılır.

## 6. İade (Refund) Senaryoları

- [x] **6.1. Tam İade**
  - Settled işlem sonrası tam tutar `ProcessRefundAsync`.
  - Beklenen: İade başarılı.

- [x] **6.2. Kısmi İade**
  - Settled işlem sonrası kısmi tutar `ProcessRefundAsync`.
  - Beklenen: Kısmi iade başarılı.

## 7. Raporlama ve Sorgulama

- [x] **7.1. Sipariş Sorgulama (Başarılı)**
  - `QueryPaymentAsync` ile mevcut işlem sorgusu.
  - Beklenen: Doğru durum döner.

- [x] **7.2. Sipariş Sorgulama (Bulunamadı)**
  - Olmayan ID ile sorgu.
  - Beklenen: `IsSuccess: false`.

---

## k6 Test Notları
- **Ortam**: Staging
- **Protokol**: HTTP/REST
- **Öncelik**: Önce Destek Servisleri (BIN/Taksit) doğrulanmalı, ardından Ödeme akışları test edilmelidir.

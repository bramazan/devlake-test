# AI Development Rules

Bu dosya, AI asistanının proje üzerinde çalışırken uyması gereken kuralları içerir.

## API İstek/Örnek Oluşturma Kuralları

### 1. Port Numarası Kontrolü
- **Asla varsayılan port numaraları kullanma** (örn. 5000, 8080)
- Her zaman `launchSettings.json` dosyasından gerçek port numarasını kontrol et
- Örnek: Bu projede API `http://localhost:5238` üzerinde çalışıyor
- Dosya yolu: `src/Payment.Api/Properties/launchSettings.json`

### 2. Idempotency Key Header
- **Tüm POST ve PATCH istekleri için zorunlu**
- Header adı: `X-Idempotency-Key`
- Bu header olmadan istek `400 Bad Request` hatası döner
- Middleware: `src/Payment.Api/Infrastructure/Middleware/IdempotencyMiddleware.cs:18`
- Örnek: `"X-Idempotency-Key: 550e8400-e29b-41d4-a716-446655440000"`

### 3. Database Verilerini Kullanma
- Örnek curl/request oluştururken **daima veritabanından gerçek veri oku**
- MerchantId gibi foreign key alanlar için DB'den mevcut değerleri kontrol et
- Örnek: Merchant ID için `docker exec -i payment-postgres psql -U postgres -d paymentdb -c "SELECT id, name FROM merchants LIMIT 5;"`
- Database adı: `paymentdb` (payment_db değil!)
- Container adı: `payment-postgres`

### 4. Curl Örneği Oluşturma Checklist
Bir API endpoint için curl örneği oluştururken:

- [ ] Port numarasını `launchSettings.json`'dan kontrol et
- [ ] POST/PATCH ise `X-Idempotency-Key` header'ını ekle
- [ ] Foreign key alanlar için DB'den gerçek değerleri oku
- [ ] Request model sınıfını oku ve tüm zorunlu alanları ekle
- [ ] Opsiyonel alanları da göster (örnek amacıyla)
- [ ] **City alanı için city CODE kullan** (örn: "34"), city name değil (örn: "Istanbul")

## Hatalardan Çıkarılan Dersler

### 2026-01-04: 3d-init Endpoint Hatası
**Hata:** Entity kayıt hatası (SYSTEM_ERROR) - "An error occurred while saving the entity changes"

**Sorunlar:**
1. ❌ Yanlış port kullanıldı: 5000 → Doğrusu: 5238
2. ❌ `X-Idempotency-Key` header'ı eksikti
3. ❌ MerchantId için DB kontrolü yapılmadı, rastgele değer kullanıldı

**Çözüm (İlk Aşama):**
- LaunchSettings.json kontrol edildi
- Idempotency middleware requirement tespit edildi
- DB'den gerçek merchant ID'ler okundu
- Doğru curl örneği oluşturuldu

**Gerçek Sorun - Çözüldü:**
- ❌ `addresses.city_code` foreign key constraint violation
- Sorun: API'ye `city: "Istanbul"` string olarak gönderilince, kod bunu doğrudan city_code olarak kullanıyordu
- `addresses.city_code` → `cities.code` foreign key var ve "Istanbul" stringi cities tablosunda yok
- Çözüm: `BuyerManagementService.cs` içinde `NormalizeCityCode` helper metodu eklendi
  - 2-digit city code ise doğrudan kullan (01-81 arası)
  - String/city name ise default "34" (İstanbul) kullan
  - Dosya: `src/Payment.Infrastructure/Services/BuyerManagementService.cs`

**Öğrenilen:**
- Foreign key constraint hataları entity validation olarak değil, DB kayıt sırasında ortaya çıkar
- Contract model ve DB schema arasında veri tipi uyumsuzlukları olabilir
- City alanı için API client'ların hem city code (34) hem city name (Istanbul) gönderebileceğini varsaymalıyız

## Genel Kurallar

### Code-First Yaklaşım
- Kod yazmadan önce **daima ilgili dosyaları oku**
- Varsayımlarda bulunma, **gerçek implementasyonu kontrol et**
- Örnek verirken **gerçek çalışan örnekler** oluştur

### Configuration Files Priority
1. `launchSettings.json` - Port, environment variables
2. `appsettings.json` / `appsettings.Development.json` - Configuration
3. Database schema & data - Foreign keys, constraints
4. Middleware & Filters - Request/Response handling rules

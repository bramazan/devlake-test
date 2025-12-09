# Loglama Sistemi Kullanım Kılavuzu

Bu kılavuz, Payment API'deki loglama sisteminin nasıl çalıştığını ve nasıl kullanılacağını açıklar.

## İçindekiler

1. [Giriş](#1-giriş)
2. [Uygulama Başlarken Ne Oluyor?](#2-uygulama-başlarken-ne-oluyor)
3. [Temel Log Kullanımı](#3-temel-log-kullanımı)
4. [Exception Loglama](#4-exception-loglama)
5. [Hassas Veri Maskeleme](#5-hassas-veri-maskeleme)
6. [Correlation ID](#6-correlation-id)
7. [Örnek Log Çıktıları](#7-örnek-log-çıktıları)
8. [Console'da Görüntüleme](#8-consoleda-görüntüleme)
9. [Sık Yapılan Hatalar](#9-sık-yapılan-hatalar)

---

## 1. Giriş

### Bu Loglama Sistemi Ne İşe Yarar?

Payment API, Serilog tabanlı yapılandırılmış (structured) bir loglama sistemi kullanır. Bu sistem:

- **Merkezi log yönetimi** sağlar (Elasticsearch, Kibana, Seq gibi araçlarla uyumlu)
- **JSON formatında** log çıktısı üretir
- **Hassas verileri otomatik maskeler** (PCI-DSS uyumlu)
- **Distributed tracing** için Correlation ID desteği sunar
- **Performans odaklı** async logging kullanır

### ECS (Elastic Common Schema) Nedir ve Neden Kullanıyoruz?

ECS, Elastic tarafından tanımlanan standart bir log formatıdır. Bu format sayesinde:

- Farklı servislerden gelen loglar **tutarlı bir yapıda** olur
- **Elasticsearch** ve **Kibana** ile sorunsuz entegrasyon sağlanır
- Log analizi ve arama işlemleri **kolaylaşır**
- Mikroservis mimarisinde **cross-service tracing** mümkün olur

Örnek ECS formatı:
```json
{
  "@timestamp": "2024-01-15T10:30:00.123Z",
  "log.level": "INFO",
  "message": "Ödeme işlemi başarılı",
  "service": {
    "name": "payment-api",
    "version": "1.0.0",
    "environment": "Production"
  },
  "trace": {
    "id": "abc123-def456",
    "span_id": "span-789"
  }
}
```

### Async Logging Neden Önemli?

Async logging, log yazma işlemlerinin uygulamanın ana thread'ini bloklamadan arka planda gerçekleşmesini sağlar:

- **Performans artışı**: HTTP istekleri log yazımı beklemez
- **Daha düşük latency**: API yanıt süreleri etkilenmez
- **Buffer mekanizması**: Loglar bellekte toplanıp toplu yazılır (varsayılan buffer: 500)

```csharp
// Program.cs'de async logging konfigürasyonu
.WriteTo.Async(a => a.Console(formatter), bufferSize: 500)
```

---

## 2. Uygulama Başlarken Ne Oluyor?

### Program.cs'deki Serilog Bootstrap Süreci

Uygulama başlarken loglama iki aşamada yapılandırılır:

```csharp
// 1. ADIM: Bootstrap Logger oluştur
// Uygulama henüz tam yapılandırılmadan önce kullanılır
Log.Logger = LoggingConfiguration.CreateBootstrapLogger();

try
{
    Log.Information("Starting Payment API...");  // Bootstrap logger ile

    var builder = WebApplication.CreateBuilder(args);

    // 2. ADIM: Tam yapılandırılmış logger
    builder.Host.UseSerilog((context, services, configuration) =>
    {
        // Servis bilgilerini al
        var serviceName = context.Configuration.GetValue<string>("Service:Name") ?? "payment-api";
        var serviceVersion = context.Configuration.GetValue<string>("Service:Version");
        var nodeName = context.Configuration.GetValue<string>("Service:Node") ?? Environment.MachineName;

        // ECS formatter oluştur
        var formatter = new StructuredLogFormatter(
            serviceName,
            serviceVersion,
            context.HostingEnvironment.EnvironmentName,
            nodeName);

        configuration
            .MinimumLevel.Information()
            .MinimumLevel.Override("Microsoft", Serilog.Events.LogEventLevel.Warning)
            .MinimumLevel.Override("Microsoft.EntityFrameworkCore", Serilog.Events.LogEventLevel.Warning)
            .Enrich.FromLogContext()
            .Enrich.WithMachineName()
            .Enrich.WithThreadId()
            .Enrich.With<SensitiveDataMaskingEnricher>()  // Hassas veri maskeleme
            .WriteTo.Async(a => a.Console(formatter));    // Async console output
    });
    
    // ... uygulama konfigürasyonu devam eder
}
catch (Exception ex)
{
    Log.Fatal(ex, "Payment API terminated unexpectedly");
}
finally
{
    Log.CloseAndFlush();  // Tüm logları yaz ve kapat
}
```

### Bootstrap Logger vs Application Logger Farkı

| Özellik | Bootstrap Logger | Application Logger |
|---------|------------------|-------------------|
| **Ne zaman kullanılır?** | Uygulama başlamadan önce | Uygulama çalışırken |
| **Konfigürasyon** | Minimal, sabit | appsettings.json'dan |
| **Enrichers** | Temel | Tam (maskeleme dahil) |
| **Amaç** | Startup hatalarını yakala | Uygulama logları |

### Örnek Başlangıç Logları

```json
{"@timestamp":"2024-01-15T10:00:00.001Z","log.level":"INFO","message":"Starting Payment API...","service":{"name":"payment-api","environment":"Development"}}
{"@timestamp":"2024-01-15T10:00:00.500Z","log.level":"INFO","message":"Payment API started successfully","service":{"name":"payment-api","version":"1.0.0","environment":"Development","node":"BURAK-PC"}}
```

---

## 3. Temel Log Kullanımı

### ILogger<T> ile Dependency Injection

Her servis veya controller'da `ILogger<T>` dependency injection ile alınır:

```csharp
public class PaymentService
{
    private readonly ILogger<PaymentService> _logger;

    // Constructor injection ile logger alınır
    public PaymentService(ILogger<PaymentService> logger)
    {
        _logger = logger;
    }

    public async Task<PaymentResult> ProcessPaymentAsync(PaymentRequest request)
    {
        _logger.LogInformation("Ödeme işlemi başlatılıyor");
        
        // İşlem kodu...
        
        _logger.LogInformation("Ödeme işlemi tamamlandı");
        return result;
    }
}
```

### Log Seviyeleri

| Seviye | Metod | Ne Zaman Kullanılır? | Örnek |
|--------|-------|---------------------|-------|
| **Debug** | `LogDebug()` | Geliştirme sırasında detaylı bilgi | Değişken değerleri, akış bilgisi |
| **Information** | `LogInformation()` | Normal işlemler, önemli olaylar | İşlem başladı/bitti, kullanıcı girişi |
| **Warning** | `LogWarning()` | Potansiyel sorunlar, beklenmeyen durumlar | Retry yapıldı, timeout yaklaşıyor |
| **Error** | `LogError()` | Hatalar, başarısız işlemler | Exception yakalandı, işlem başarısız |
| **Fatal/Critical** | `LogCritical()` | Kritik hatalar, uygulama durması | Veritabanı bağlantısı koptu |

```csharp
// Debug - Sadece Development'ta görünür
_logger.LogDebug("Request detayları: {@RequestDetails}", new { Headers = request.Headers });

// Information - Normal işlem akışı
_logger.LogInformation("Kullanıcı giriş yaptı: {UserId}", userId);

// Warning - Dikkat edilmesi gereken durum
_logger.LogWarning("Ödeme yeniden deneniyor. Deneme: {RetryCount}", retryCount);

// Error - Hata durumu
_logger.LogError(ex, "Ödeme işlemi başarısız: {TransactionId}", transactionId);

// Critical - Kritik sistem hatası
_logger.LogCritical("Veritabanı bağlantısı kayboldu!");
```

### Structured Logging Nedir ve Nasıl Yapılır?

Structured logging, log mesajlarına **aranabilir ve filtrelenebilir** özellikler ekler.

#### ❌ Yanlış Yöntem (String Interpolation)
```csharp
// YAPMAYIN! Bu şekilde Amount aranamaz
_logger.LogInformation($"Ödeme alındı: {amount} TL, Müşteri: {customerId}");
```

#### ✅ Doğru Yöntem (Structured Logging)
```csharp
// DOĞRU! Amount ve CustomerId ayrı field olarak kaydedilir
_logger.LogInformation("Ödeme alındı: {Amount} TL, Müşteri: {CustomerId}", 
    amount, customerId);
```

#### ✅ Nesne ile Structured Logging (Önerilen)
```csharp
// Karmaşık nesneler için @ operatörü kullanın
_logger.LogInformation("Sipariş işleniyor: {@Order}", new 
{ 
    OrderId = 12345, 
    Amount = 150.50m,
    Currency = "TRY",
    CustomerId = "cust-001"
});
```

**@** operatörü nesneyi "destructure" eder ve her özelliği ayrı ayrı loglar:

```json
{
  "message": "Sipariş işleniyor: { OrderId = 12345, Amount = 150.50, Currency = TRY, CustomerId = cust-001 }",
  "payload": {
    "Order": {
      "OrderId": 12345,
      "Amount": 150.50,
      "Currency": "TRY",
      "CustomerId": "cust-001"
    }
  }
}
```

### Scope ile Contextual Logging

Bir işlem boyunca tüm loglara ortak bilgi eklemek için scope kullanın:

```csharp
public async Task ProcessTransactionAsync(string transactionId, string merchantId)
{
    using (_logger.BeginScope(new Dictionary<string, object?>
    {
        ["TransactionId"] = transactionId,
        ["MerchantId"] = merchantId,
        ["StartTime"] = DateTime.UtcNow
    }))
    {
        _logger.LogInformation("İşlem başladı");           // TransactionId ve MerchantId otomatik eklenir
        await ValidateAsync();
        _logger.LogInformation("Validasyon tamamlandı");   // TransactionId ve MerchantId otomatik eklenir
        await ChargeAsync();
        _logger.LogInformation("Ödeme alındı");            // TransactionId ve MerchantId otomatik eklenir
    }
}
```

---

## 4. Exception Loglama

### Exception'ı Nasıl Loglamalıyım?

Exception loglarken **mutlaka** exception nesnesini ilk parametre olarak geçirin:

```csharp
try
{
    await ProcessPaymentAsync(request);
}
catch (Exception ex)
{
    // ✅ DOĞRU: Exception ilk parametre
    _logger.LogError(ex, "Ödeme işlemi başarısız: {@Request}", new 
    { 
        TransactionId = request.TransactionId,
        Amount = request.Amount,
        Currency = request.Currency
    });
    
    throw; // Exception'ı yukarı fırlat veya işle
}
```

### Stack Trace Otomatik Mi Ekleniyor?

**Evet!** Exception'ı `LogError(ex, ...)` şeklinde geçtiğinizde:
- Exception tipi (`error.type`)
- Exception mesajı (`error.message`)
- Stack trace (`error.stack_trace`)

otomatik olarak JSON çıktısına eklenir.

### Neden `_logger.LogError(ex, "message")` Formatı Kullanılmalı?

```csharp
// ❌ YANLIŞ: Stack trace kaybolur
_logger.LogError("Hata: " + ex.Message);

// ❌ YANLIŞ: Exception düzgün formatlanmaz
_logger.LogError(ex.ToString());

// ❌ YANLIŞ: Exception structured olarak kaydedilmez
_logger.LogError("Hata oluştu: {Exception}", ex);

// ✅ DOĞRU: Exception ilk parametre olmalı
_logger.LogError(ex, "Ödeme başarısız: {TransactionId}", transactionId);
```

### Payment Domain Örneği

```csharp
public class PaymentProcessor
{
    private readonly ILogger<PaymentProcessor> _logger;
    private readonly IBankConnector _bankConnector;

    public PaymentProcessor(ILogger<PaymentProcessor> logger, IBankConnector bankConnector)
    {
        _logger = logger;
        _bankConnector = bankConnector;
    }

    public async Task<PaymentResult> ChargeAsync(PaymentRequest request)
    {
        _logger.LogInformation("Ödeme işlemi başlatılıyor: {@PaymentInfo}", new
        {
            TransactionId = request.TransactionId,
            Amount = request.Amount,
            Currency = request.Currency,
            MerchantId = request.MerchantId
            // NOT: CardNumber burada YOK - hassas veri!
        });

        try
        {
            var response = await _bankConnector.ProcessAsync(request);
            
            if (response.IsSuccess)
            {
                _logger.LogInformation("Ödeme başarılı: {TransactionId}, Banka Ref: {BankReference}", 
                    request.TransactionId, response.BankReference);
            }
            else
            {
                _logger.LogWarning("Ödeme reddedildi: {TransactionId}, Sebep: {RejectReason}", 
                    request.TransactionId, response.RejectReason);
            }

            return response;
        }
        catch (BankTimeoutException ex)
        {
            _logger.LogError(ex, "Banka timeout: {@TransactionInfo}", new
            {
                TransactionId = request.TransactionId,
                BankCode = request.BankCode,
                TimeoutSeconds = ex.TimeoutSeconds
            });
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Beklenmeyen hata: {TransactionId}", request.TransactionId);
            throw;
        }
    }
}
```

---

## 5. Hassas Veri Maskeleme

Payment API, PCI-DSS uyumluluğu için hassas verileri **otomatik olarak maskeler**.

### Kart Numarası Loglarken Ne Oluyor?

`SensitiveDataMaskingEnricher` sınıfı, log'a yazılmadan önce hassas verileri tespit edip maskeler:

```csharp
// Kod
_logger.LogInformation("Kart ile ödeme: CardNumber={CardNumber}", "4111111111111111");

// Log çıktısı (maskelenmiş)
// CardNumber: 411111******1111  (İlk 6 ve son 4 hane görünür - PCI-DSS kuralı)
```

### Hangi Veriler Maskelenir?

| Veri Tipi | Maskeleme Kuralı | Örnek |
|-----------|-----------------|-------|
| **Kart Numarası** | İlk 6 + son 4 görünür | `411111******1111` |
| **CVV/CVC** | Tamamen gizli | `***` |
| **PIN** | Tamamen gizli | `***` |
| **Email** | Kısmi maskeleme | `j***e@e***e.com` |
| **IBAN** | Ülke kodu + son 4 | `TR********************1326` |
| **Password/Secret** | Tamamen gizli | `***MASKED***` |
| **Token/ApiKey** | Tamamen gizli | `***MASKED***` |

### Property İsmine Göre Maskeleme

Aşağıdaki property isimleri otomatik olarak hassas kabul edilir:

```
CardNumber, PAN, CreditCardNumber, DebitCardNumber, AccountNumber,
CVV, CVV2, CVC, CVC2, SecurityCode, PIN, Password, Secret,
Token, ApiKey, AccessToken, RefreshToken, PrivateKey, SecretKey,
IBAN, BankAccountNumber
```

```csharp
// Bu property isimleri otomatik maskelenir
_logger.LogInformation("İşlem: {PAN}, Güvenlik: {CVV}", 
    "5555444433332222", "123");

// Çıktı: PAN=555544******2222, CVV=***
```

### İçerik Analizi ile Maskeleme

Property ismi ne olursa olsun, içerik analiz edilir:

```csharp
// "data" özel bir isim değil ama içerik kart numarası formatında
_logger.LogInformation("Gelen veri: {Data}", "4111111111111111");

// Çıktı: Data=411111******1111
```

### Nelere Dikkat Etmeli?

1. **Hassas veriyi hiç loglamayın** - En güvenli yöntem
   ```csharp
   // ❌ Risksiz değil (maskelense bile)
   _logger.LogInformation("Kart: {CardNumber}", cardNumber);
   
   // ✅ Daha güvenli
   _logger.LogInformation("Kart ile ödeme: BIN={BIN}, Son4={LastFour}", 
       cardNumber[..6], cardNumber[^4..]);
   ```

2. **Nesne içindeki hassas verilere dikkat edin**
   ```csharp
   // ❌ Tüm request loglama (içinde kart bilgisi olabilir)
   _logger.LogInformation("Request: {@Request}", request);
   
   // ✅ Sadece gerekli alanları loglayın
   _logger.LogInformation("Request: {@RequestInfo}", new 
   {
       request.TransactionId,
       request.Amount,
       request.MerchantId
       // CardNumber yok!
   });
   ```

3. **Sistem ID'leri maskelenmez**
   ```csharp
   // Bu ID'ler maskelenmez (trace için gerekli)
   // CorrelationId, TraceId, SpanId, RequestId, ActivityId
   ```

---

## 6. Correlation ID

### X-Correlation-Id Header'ı Nedir?

Correlation ID, bir işlemin tüm sistemler arasında takip edilmesini sağlayan benzersiz bir tanımlayıcıdır.

```
Client → API Gateway → Payment API → Bank Connector → Bank
         ↓               ↓              ↓
    X-Correlation-Id aynı kalır, tüm loglar bağlantılı
```

### Nasıl Çalışır?

1. **İstek geldiğinde**: `CorrelationIdMiddleware` devreye girer
2. **Header kontrolü**: `X-Correlation-Id` veya `X-Request-Id` header'ı aranır
3. **Yoksa oluşturulur**: Yeni bir GUID üretilir
4. **Context'e yazılır**: `AsyncLocal` ile tüm thread'lerde erişilebilir
5. **Loglara eklenir**: `LogContext.PushProperty` ile her loga dahil edilir
6. **Response'a eklenir**: Yanıt header'ına da eklenir

```csharp
// CorrelationIdMiddleware.cs'den
public async Task InvokeAsync(HttpContext context)
{
    var correlationId = GetCorrelationIdFromRequest(context);
    var spanId = GetSpanIdFromRequest(context);
    
    CorrelationIdContext.Set(correlationId, spanId);
    
    // Response header'ına ekle
    context.Response.OnStarting(() =>
    {
        context.Response.Headers["X-Correlation-Id"] = correlationId;
        return Task.CompletedTask;
    });
    
    // Tüm loglara otomatik ekle
    using (LogContext.PushProperty("CorrelationId", correlationId))
    using (LogContext.PushProperty("SpanId", spanId))
    {
        await _next(context);
    }
}
```

### Distributed Tracing İçin Nasıl Kullanılır?

```csharp
// Başka bir servise istek atarken Correlation ID'yi ilet
public async Task<T> CallExternalServiceAsync<T>(string url)
{
    var request = new HttpRequestMessage(HttpMethod.Get, url);
    
    // Mevcut correlation ID'yi header'a ekle
    request.Headers.Add("X-Correlation-Id", CorrelationIdContext.CorrelationId);
    request.Headers.Add("X-Span-Id", CorrelationIdContext.SpanId);
    
    var response = await _httpClient.SendAsync(request);
    return await response.Content.ReadFromJsonAsync<T>();
}
```

### Log'larda trace.id Alanı

Her log kaydında otomatik olarak `trace` bilgisi bulunur:

```json
{
  "@timestamp": "2024-01-15T10:30:00.123Z",
  "log.level": "INFO",
  "message": "Ödeme işlemi başarılı",
  "trace": {
    "id": "abc123-def456-ghi789",
    "span_id": "span-001"
  }
}
```

Bu sayede Kibana'da tüm ilişkili logları bulabilirsiniz:

```
trace.id: "abc123-def456-ghi789"
```

---

## 7. Örnek Log Çıktıları

### Normal Info Log

```csharp
_logger.LogInformation("Ödeme işlemi başarılı: {TransactionId}, Tutar: {Amount}", 
    "txn-12345", 150.50m);
```

**Çıktı:**
```json
{
  "@timestamp": "2024-01-15T10:30:00.123Z",
  "log.level": "INFO",
  "message": "Ödeme işlemi başarılı: txn-12345, Tutar: 150.50",
  "service": {
    "name": "payment-api",
    "version": "1.0.0",
    "environment": "Development",
    "node": "BURAK-PC"
  },
  "trace": {
    "id": "abc123-def456",
    "span_id": "span-789"
  },
  "code": {
    "namespace": "Payment.Application.PaymentService"
  },
  "payload": {
    "TransactionId": "txn-12345",
    "Amount": 150.50
  }
}
```

### Error Log with Exception

```csharp
try
{
    await bankConnector.ProcessAsync(request);
}
catch (BankConnectionException ex)
{
    _logger.LogError(ex, "Banka bağlantı hatası: {BankCode}", "AKBANK");
}
```

**Çıktı:**
```json
{
  "@timestamp": "2024-01-15T10:30:05.456Z",
  "log.level": "ERROR",
  "message": "Banka bağlantı hatası: AKBANK",
  "service": {
    "name": "payment-api",
    "version": "1.0.0",
    "environment": "Development",
    "node": "BURAK-PC"
  },
  "trace": {
    "id": "abc123-def456",
    "span_id": "span-789"
  },
  "code": {
    "namespace": "Payment.Infrastructure.BankConnector"
  },
  "error": {
    "type": "Payment.Domain.Exceptions.BankConnectionException",
    "message": "Connection to bank timed out after 30 seconds",
    "stack_trace": "   at Payment.Infrastructure.BankConnector.ProcessAsync(...)\n   at Payment.Application.PaymentService.ChargeAsync(...)"
  },
  "payload": {
    "BankCode": "AKBANK"
  }
}
```

### Hassas Veri İçeren Log (Maskelenmiş)

```csharp
_logger.LogInformation("Kart ile ödeme: CardNumber={CardNumber}, CVV={CVV}, Email={Email}",
    "4111111111111111", "123", "john.doe@example.com");
```

**Çıktı (maskelenmiş):**
```json
{
  "@timestamp": "2024-01-15T10:30:10.789Z",
  "log.level": "INFO",
  "message": "Kart ile ödeme: CardNumber=411111******1111, CVV=***, Email=j***e@e***e.com",
  "service": {
    "name": "payment-api",
    "version": "1.0.0",
    "environment": "Development",
    "node": "BURAK-PC"
  },
  "trace": {
    "id": "abc123-def456",
    "span_id": "span-789"
  },
  "payload": {
    "CardNumber": "411111******1111",
    "CVV": "***",
    "Email": "j***e@e***e.com"
  }
}
```

---

## 8. Console'da Görüntüleme

### Development Ortamında Loglar Nasıl Görünüyor?

Development ortamında loglar console'a JSON formatında yazılır:

```bash
$ dotnet run

{"@timestamp":"2024-01-15T10:30:00.001Z","log.level":"INFO","message":"Starting Payment API...","service":{"name":"payment-api"}}
{"@timestamp":"2024-01-15T10:30:00.500Z","log.level":"INFO","message":"Payment API started successfully","service":{"name":"payment-api","version":"1.0.0","environment":"Development"}}
{"@timestamp":"2024-01-15T10:30:05.123Z","log.level":"INFO","message":"Request started with CorrelationId: abc-123","trace":{"id":"abc-123","span_id":"span-001"}}
```

### JSON Formatı Neden Okunması Zor ve Ne Yapmalı?

JSON formatı **production'da** log aggregation araçları için idealdir, ancak **development'ta** okunması zordur.

#### Çözüm 1: jq ile Okuma

```bash
# Tüm logları güzel formatla
dotnet run 2>&1 | jq '.'

# Sadece ERROR seviyesindeki loglar
dotnet run 2>&1 | jq 'select(.["log.level"] == "ERROR")'

# Sadece mesajları göster
dotnet run 2>&1 | jq '.message'

# Belirli bir correlation ID'ye ait loglar
dotnet run 2>&1 | jq 'select(.trace.id == "abc-123")'
```

#### Çözüm 2: VS Code Terminal Eklentileri

- **JSON Log Viewer** eklentisi JSON logları otomatik formatlar
- **Output Colorizer** renklendirme sağlar

#### Çözüm 3: Seq Kullanımı (Önerilen)

Development için Seq kullanmak en iyi deneyimi sağlar:

```bash
# Docker ile Seq başlat
docker run -d --name seq -e ACCEPT_EULA=Y -p 5341:80 datalust/seq

# appsettings.Development.json'a ekle
{
  "Serilog": {
    "WriteTo": [
      {
        "Name": "Seq",
        "Args": { "serverUrl": "http://localhost:5341" }
      }
    ]
  }
}
```

Seq'e http://localhost:5341 adresinden erişip logları görsel olarak inceleyebilirsiniz.

---

## 9. Sık Yapılan Hatalar

### ❌ Hata 1: String Interpolation Kullanmak

```csharp
// ❌ YANLIŞ: Structured logging avantajları kaybolur
var message = $"Ödeme başarısız: {transactionId}, Tutar: {amount}";
_logger.LogError(message);

// ❌ YANLIŞ: Değişkenler ayrı field olarak kaydedilmez
_logger.LogError($"Ödeme başarısız: {transactionId}");

// ✅ DOĞRU: Template + parametreler
_logger.LogError("Ödeme başarısız: {TransactionId}, Tutar: {Amount}", 
    transactionId, amount);
```

**Neden önemli?**
- String interpolation ile loglarda `TransactionId` aranamaz
- Structured logging ile Kibana'da `payload.TransactionId: "txn-123"` şeklinde filtreleme yapılabilir

### ❌ Hata 2: Hassas Veriyi Direkt Loglamak

```csharp
// ❌ YANLIŞ: Maskeleme çalışsa bile riskli
_logger.LogInformation("Kart bilgisi: {@CardInfo}", request.CardInfo);

// ❌ YANLIŞ: Tüm request'i loglamak
_logger.LogDebug("Request: {@Request}", httpRequest);

// ✅ DOĞRU: Sadece gerekli ve güvenli alanları logla
_logger.LogInformation("Ödeme: {TransactionId}, BIN: {BIN}, Son4: {Last4}", 
    request.TransactionId,
    request.CardNumber[..6],
    request.CardNumber[^4..]);
```

### ❌ Hata 3: Exception'ı Yutmak

```csharp
// ❌ YANLIŞ: Catch içinde loglamamak
try
{
    await ProcessAsync();
}
catch (Exception)
{
    // Sessizce yutuldu, hiçbir iz yok!
}

// ❌ YANLIŞ: Sadece mesaj loglamak
catch (Exception ex)
{
    _logger.LogError("Hata oluştu: " + ex.Message);
    // Stack trace kayboldu!
}

// ✅ DOĞRU: Exception'ı tam olarak logla
catch (Exception ex)
{
    _logger.LogError(ex, "İşlem başarısız: {TransactionId}", transactionId);
    throw; // veya uygun şekilde işle
}
```

### ❌ Hata 4: Yanlış Log Seviyesi Kullanmak

```csharp
// ❌ YANLIŞ: Her şeyi Error olarak loglamak
_logger.LogError("Kullanıcı giriş yaptı"); // Bu hata değil!

// ❌ YANLIŞ: Hataları Information olarak loglamak
catch (Exception ex)
{
    _logger.LogInformation("Bir şeyler ters gitti"); // Bu Information değil!
}

// ✅ DOĞRU: Uygun seviye kullan
_logger.LogInformation("Kullanıcı giriş yaptı: {UserId}", userId);
_logger.LogError(ex, "Ödeme işlemi başarısız: {TransactionId}", transactionId);
```

### ❌ Hata 5: Scope'u Yanlış Kullanmak

```csharp
// ❌ YANLIŞ: Her log için yeni scope
for (var i = 0; i < items.Count; i++)
{
    using (_logger.BeginScope(new { ItemId = items[i].Id }))
    {
        _logger.LogInformation("İşleniyor");
    }
}

// ✅ DOĞRU: Mantıksal birim için tek scope
using (_logger.BeginScope(new { BatchId = batchId, ItemCount = items.Count }))
{
    foreach (var item in items)
    {
        _logger.LogInformation("İşleniyor: {ItemId}", item.Id);
    }
}
```

---

## Özet

| Ne Yapmalı? | Nasıl? |
|-------------|--------|
| Logger almak | `ILogger<T>` constructor injection |
| Basit log | `_logger.LogInformation("Mesaj")` |
| Structured log | `_logger.LogInformation("İşlem: {Id}", id)` |
| Nesne loglamak | `_logger.LogInformation("Data: {@Object}", obj)` |
| Exception loglamak | `_logger.LogError(ex, "Hata: {Id}", id)` |
| Correlation ID almak | `CorrelationIdContext.CorrelationId` |
| Scope kullanmak | `using (_logger.BeginScope(...))` |

---

## Ek Kaynaklar

- [Serilog Resmi Dokümantasyon](https://serilog.net/)
- [ECS - Elastic Common Schema](https://www.elastic.co/guide/en/ecs/current/index.html)
- [PCI-DSS Logging Requirements](https://www.pcisecuritystandards.org/)
- [Structured Logging Best Practices](https://messagetemplates.org/)
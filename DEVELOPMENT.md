# Payment API - Geliştirme Ortamı

Bu doküman, Payment API projesini yerel geliştirme ortamında nasıl çalıştıracağınızı açıklar.

## Ön Koşullar

- Docker ve Docker Compose
- .NET 9.0 SDK
- PostgreSQL Client Araçları (opsiyonel)

## Kurulum

### 1. Bağımlılıkları Başlatma (Docker Compose)

Projenin bağımlılıklarını (PostgreSQL, Redis, RabbitMQ, Formance Ledger) Docker Compose ile başlatın:

```bash
# Bağımlılıkları başlat
docker-compose -f docker-compose.dev.yml up -d

# Servislerin durumunu kontrol et
docker-compose -f docker-compose.dev.yml ps

# Logları görüntüle (opsiyonel)
docker-compose -f docker-compose.dev.yml logs -f
```

#### Bağımlılık Servisleri

Aşağıdaki servisler başlatılacaktır:

| Servis | Port | Açıklama |
|--------|------|----------|
| PostgreSQL | 5433 | Ana veritabanı |
| Redis | 6379 | Cache ve distributed locking |
| RabbitMQ | 5672 (AMQP), 15672 (Management UI) | Message broker |
| Formance Ledger | 3068 | Double-entry accounting ledger |

**RabbitMQ Management UI**: http://localhost:15672 (kullanıcı adı: `guest`, şifre: `guest`)

### 2. Veritabanı Migrasyonlarını Uygulama

İlk çalıştırmada veritabanı şemasını oluşturmak için migration'ları uygulayın:

```bash
dotnet ef database update \
  --project src/Payment.Infrastructure/Payment.Infrastructure.csproj \
  --startup-project src/Payment.Api/Payment.Api.csproj
```

### 3. API'yi Debug Modda Çalıştırma

API'yi hot reload özelliği ile debug modda başlatın:

```bash
# Hot reload ile çalıştır (önerilen)
dotnet watch --project src/Payment.Api/Payment.Api.csproj

# Veya normal şekilde çalıştır
dotnet run --project src/Payment.Api/Payment.Api.csproj
```

API şu adreste çalışıyor olacak:
- **HTTP**: http://localhost:5238
- **HTTPS**: https://localhost:7259

### 4. API'yi Test Etme

Health check endpoint'ini kontrol edin:

```bash
curl http://localhost:5238/health
```

Başarılı yanıt: `Healthy`

## Konfigürasyon

### Ortam Değişkenleri

`.env` dosyasında aşağıdaki ortam değişkenleri tanımlıdır:

```env
# PostgreSQL
POSTGRES_USER=postgres
POSTGRES_PASSWORD=postgres
POSTGRES_DB=paymentdb
POSTGRES_PORT=5433

# Redis
REDIS_PORT=6379

# RabbitMQ
RABBITMQ_DEFAULT_USER=guest
RABBITMQ_DEFAULT_PASS=guest
RABBITMQ_PORT=5672
RABBITMQ_MANAGEMENT_PORT=15672

# Formance Ledger
LEDGER_DB=ledgerdb
LEDGER_PORT=3068
```

### API Ayarları

API ayarları `appsettings.json` ve `appsettings.Development.json` dosyalarında bulunur:

- **Database Connection**: PostgreSQL (localhost:5433)
- **Redis**: localhost:6379
- **RabbitMQ**: localhost:5672
- **Formance Ledger**: http://localhost:3068

## Geliştirme İpuçları

### Hot Reload

`dotnet watch` kullanarak API'yi başlattığınızda, kod değişiklikleriniz otomatik olarak yeniden derlenir ve API yeniden başlatılır. Bu, geliştirme sürecini hızlandırır.

```bash
dotnet watch 🔥 Hot reload enabled. For a list of supported edits, see https://aka.ms/dotnet/hot-reload.
dotnet watch 💡 Press Ctrl+R to restart.
```

### Debugger ile Çalıştırma

Visual Studio Code veya Rider kullanıyorsanız:

1. IDE'nizde projeyi açın
2. `Payment.Api` projesini startup project olarak seçin
3. F5 tuşuna basarak debugger'ı başlatın

### Migration Oluşturma

Yeni bir migration oluşturmak için:

```bash
dotnet ef migrations add MigrationName \
  --project src/Payment.Infrastructure/Payment.Infrastructure.csproj \
  --startup-project src/Payment.Api/Payment.Api.csproj
```

## Servisleri Durdurma

### API'yi Durdurma

Terminal'de `Ctrl+C` tuşlarına basın.

### Docker Servislerini Durdurma

```bash
# Servisleri durdur (veriler korunur)
docker-compose -f docker-compose.dev.yml stop

# Servisleri tamamen kaldır (veriler korunur)
docker-compose -f docker-compose.dev.yml down

# Servisleri ve volumeleri kaldır (veriler silinir!)
docker-compose -f docker-compose.dev.yml down -v
```

## Sorun Giderme

### Port Çakışması

Eğer portlar doluysa, `.env` dosyasındaki port numaralarını değiştirebilirsiniz.

### Container Başlamıyor

```bash
# Logları kontrol et
docker-compose -f docker-compose.dev.yml logs [servis-adı]

# Örnek: PostgreSQL loglarını görüntüle
docker-compose -f docker-compose.dev.yml logs postgres
```

### Veritabanı Bağlantı Hatası

1. PostgreSQL container'ının çalıştığından emin olun:
   ```bash
   docker-compose -f docker-compose.dev.yml ps postgres
   ```

2. Health check durumunu kontrol edin:
   ```bash
   docker exec payment-postgres pg_isready -U postgres -d paymentdb
   ```

### Migration Hatası

Eğer migration hatası alırsanız:

```bash
# Veritabanını sıfırlayın
docker-compose -f docker-compose.dev.yml down -v
docker-compose -f docker-compose.dev.yml up -d

# Migration'ları tekrar uygulayın
dotnet ef database update \
  --project src/Payment.Infrastructure/Payment.Infrastructure.csproj \
  --startup-project src/Payment.Api/Payment.Api.csproj
```

## Üretim Build'i

Üretim için build almak isterseniz:

```bash
dotnet publish src/Payment.Api/Payment.Api.csproj \
  -c Release \
  -o ./publish
```

## Ek Kaynaklar

- [ASP.NET Core Documentation](https://docs.microsoft.com/en-us/aspnet/core/)
- [Entity Framework Core](https://docs.microsoft.com/en-us/ef/core/)
- [Docker Compose](https://docs.docker.com/compose/)
- [Formance Ledger](https://docs.formance.com/)

# Test ve Bağlantı Rehberi

Bu doküman, kurulan Docker ortamını nasıl test edeceğinizi ve servislere nasıl bağlanacağınızı açıklar.

## Servisleri Başlatma

```bash
cd pos/Payment

# Sadece altyapı servislerini başlat
docker compose up -d postgres redis rabbitmq

# API'yi lokal çalıştır (debug için)
cd src/Payment.Api
dotnet run --launch-profile http
```

## 1. Health Check Endpoint'leri

API çalışırken tüm bağlantıları tek seferde kontrol edebilirsiniz:

```bash
# Tüm servislerin detaylı durumu
curl http://localhost:5238/health | jq .

# Sadece ready check
curl http://localhost:5238/health/ready

# Sadece liveness check
curl http://localhost:5238/health/live
```

**Örnek Çıktı:**
```json
{
  "status": "Healthy",
  "entries": {
    "postgresql": { "status": "Healthy", "tags": ["ready", "db"] },
    "redis": { "status": "Healthy", "tags": ["ready", "redis"] },
    "rabbitmq": { "status": "Healthy", "tags": ["ready", "messaging"] }
  }
}
```

## 2. Veritabanı Bağlantısı (DataGrip, DBeaver vb.)

| Alan | Değer |
|------|-------|
| Host | `localhost` |
| Port | `5433` |
| User | `postgres` |
| Password | `postgres` |
| Database | `paymentdb` |

**Terminal Test:**
```bash
docker exec payment-postgres psql -U postgres -d paymentdb -c "SELECT 1 as ping;"
```

## 3. Redis Testi

| Alan | Değer |
|------|-------|
| Host | `localhost` |
| Port | `6379` |

**Terminal Test:**
```bash
docker exec payment-redis redis-cli PING
# PONG

# Yazma/Okuma testi
docker exec payment-redis redis-cli SET test "hello" && \
docker exec payment-redis redis-cli GET test && \
docker exec payment-redis redis-cli DEL test
```

## 4. RabbitMQ

| Alan | Değer |
|------|-------|
| Management UI | http://localhost:15672 |
| User | `guest` |
| Password | `guest` |
| AMQP Port | `5672` |

**Terminal Test:**
```bash
docker exec payment-rabbitmq rabbitmq-diagnostics -q ping
# Ping succeeded
```

## 5. API Testi

| Endpoint | URL |
|----------|-----|
| Scalar UI | http://localhost:5238/scalar/v1 |
| OpenAPI JSON | http://localhost:5238/openapi/v1.json |
| Health Check | http://localhost:5238/health |
| Log Test | http://localhost:5238/log-test |

**BIN Lookup Test:**
```bash
curl http://localhost:5238/v1/bins/41111111
```

## Docker Komutları

```bash
# Tüm servisleri başlat
docker compose up -d

# Servisleri durdur
docker compose down

# API'yi yeniden build et
docker compose build --no-cache api && docker compose up -d api

# Logları izle
docker compose logs -f api
```

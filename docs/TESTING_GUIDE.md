# Test ve Bağlantı Rehberi

Bu doküman, kurulan Docker ortamını nasıl test edeceğinizi ve servislere nasıl bağlanacağınızı açıklar.

## 1. Veritabanı Bağlantısı (DataGrip, DBeaver vb.)

PostgreSQL veritabanına bağlanmak için aşağıdaki bilgileri kullanabilirsiniz:

*   **Host:** `localhost`
*   **Port:** `5433` (Dikkat: Standart 5432 portu yerine 5433 kullanıyoruz)
*   **User:** `postgres`
*   **Password:** `postgres`
*   **Database:** `paymentdb`

**DataGrip Kurulum Adımları:**
1.  DataGrip'i açın ve sol üstteki `+` butonuna tıklayın.
2.  `Data Source` -> `PostgreSQL` seçeneğini seçin.
3.  **Host** kısmına `localhost` yazın.
4.  **Port** kısmını `5433` olarak değiştirin.
5.  **User** ve **Password** alanlarına `postgres` yazın.
6.  **Database** alanına `paymentdb` yazın.
7.  `Test Connection` butonuna tıklayarak bağlantıyı doğrulayın.
8.  Bağlantı başarılıysa `OK` diyerek kaydedin.

## 2. RabbitMQ Yönetim Paneli

RabbitMQ yönetim paneline tarayıcınızdan erişebilirsiniz:

*   **URL:** [http://localhost:15672](http://localhost:15672)
*   **Kullanıcı Adı:** `guest`
*   **Şifre:** `guest`

Buradan kuyrukları (queues), bağlantıları (connections) ve kanalları (channels) izleyebilirsiniz.

## 3. Redis Testi

Redis'in çalışıp çalışmadığını test etmek için terminalden veya bir Redis istemcisi (RedisInsight vb.) ile bağlanabilirsiniz.

**Terminal ile Test (Docker içinden):**
Terminalde şu komutu çalıştırın:
```bash
docker exec -it payment-redis redis-cli ping
```
Eğer her şey yolundaysa `PONG` cevabını almalısınız.

**Redis GUI (RedisInsight vb.) Bağlantı Bilgileri:**
*   **Host:** `localhost`
*   **Port:** `6379`

## 4. API Testi

API'nin çalışıp çalışmadığını kontrol etmek için tarayıcınızdan Scalar API Reference arayüzüne gidebilirsiniz:

*   **Scalar UI:** [http://localhost:8080/scalar/v1](http://localhost:8080/scalar/v1)
*   **OpenAPI JSON:** [http://localhost:8080/openapi/v1.json](http://localhost:8080/openapi/v1.json)
*   **Test Endpoint:** [http://localhost:8080/weatherforecast](http://localhost:8080/weatherforecast)

Not: Şu an için sadece temel altyapı kuruldu, API üzerinde henüz iş mantığı endpointleri bulunmamaktadır.

Docker:

cd pos/Payment && docker compose down && docker compose build --no-cache api && docker compose up -d



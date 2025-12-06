# Payment POS System

Bu proje, modern .NET teknolojileri ve Clean Architecture prensipleri kullanılarak geliştirilmiş bir ödeme sistemi altyapısıdır.

## 🚀 Teknolojiler

Proje aşağıdaki teknolojiler ve kütüphaneler üzerine inşa edilmiştir:

*   **.NET 10.0**: En güncel .NET framework sürümü.
*   **ASP.NET Core Web API**: RESTful API servisleri için.
*   **Clean Architecture**: Modüler, test edilebilir ve bakımı kolay bir yapı için katmanlı mimari (Api, Application, Domain, Infrastructure).
*   **Temporalio**: Dayanıklı ve güvenilir iş akışları (workflows) için.
*   **Serilog**: Yapılandırılmış loglama için.
*   **FluentValidation**: Nesne doğrulama kuralları için.
*   **OpenAPI (Swagger)**: API dokümantasyonu ve testi için.

## 📂 Proje Yapısı

*   **src/Payment.Api**: API giriş noktası, controller'lar ve yapılandırmalar.
*   **src/Payment.Application**: İş mantığı, servisler ve kullanım senaryoları (Use Cases).
*   **src/Payment.Domain**: Varlıklar (Entities), değer nesnleri (Value Objects) ve arayüzler.
*   **src/Payment.Infrastructure**: Veritabanı erişimi, dış servis entegrasyonları.
*   **src/Payment.Workflow**: Temporal tabanlı arka plan iş akışları ve worker servisleri.

## 🛠️ Kurulum ve Çalıştırma

Projeyi yerel ortamınızda çalıştırmak için aşağıdaki adımları izleyin:

### Gereksinimler

*   .NET 10.0 SDK
*   Visual Studio 2022 / VS Code veya JetBrains Rider
*   (Opsiyonel) Temporal Server (Workflow projesi için gereklidir)

### Adımlar

1.  **Repoyu Klonlayın:**
    ```bash
    git clone https://github.com/payment-pos/payment.git
    cd payment/pos/Payment
    ```

2.  **Bağımlılıkları Yükleyin:**
    ```bash
    dotnet restore
    ```

3.  **API Projesini Çalıştırın:**
    ```bash
    cd src/Payment.Api
    dotnet run
    ```
    API varsayılan olarak `https://localhost:5001` (veya `http://localhost:5000`) adresinde çalışacaktır. Swagger arayüzüne `/openapi/v1.json` (veya yapılandırılmışsa `/swagger`) adresinden erişebilirsiniz.

4.  **Workflow Projesini Çalıştırın (Opsiyonel):**
    Eğer Temporal iş akışlarını test etmek istiyorsanız, öncelikle yerel bir Temporal sunucusu çalıştırın, ardından:
    ```bash
    cd src/Payment.Workflow
    dotnet run
    ```

## 🧪 Test

Örnek bir hata yönetimi testi için tarayıcınızda veya Postman'de şu adrese istek atabilirsiniz:
`GET /error-test`

Hava durumu tahmini örneği için:
`GET /weatherforecast`

## 🤝 Katkıda Bulunma

1.  Bu repoyu forklayın.
2.  Yeni bir özellik dalı (feature branch) oluşturun (`git checkout -b feature/yeni-ozellik`).
3.  Değişikliklerinizi commit edin (`git commit -m 'Yeni özellik eklendi'`).
4.  Dalınızı pushlayın (`git push origin feature/yeni-ozellik`).
5.  Bir Pull Request oluşturun.

## 📄 Lisans

Bu proje [MIT Lisansı](LICENSE) altında lisanslanmıştır.
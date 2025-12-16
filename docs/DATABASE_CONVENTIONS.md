# Veritabanı Konvansiyonları

Bu doküman, Payment projesi için veritabanı isimlendirme kurallarını ve kullanılan paketleri açıklar.

## Snake Case Naming Convention

Proje, `EFCore.NamingConventions` paketi kullanarak tüm veritabanı objelerini **snake_case** formatında oluşturur.

### Kullanılan Paket

```xml
<PackageReference Include="EFCore.NamingConventions" Version="10.0.0-rc.2" />
```

### Konfigürasyon

**DependencyInjection.cs:**
```csharp
services.AddDbContext<ApplicationDbContext>(options =>
    options.UseNpgsql(configuration.GetConnectionString("DefaultConnection"))
           .UseSnakeCaseNamingConvention());
```

**DesignTimeDbContextFactory.cs (EF CLI için):**
```csharp
optionsBuilder
    .UseNpgsql(connectionString)
    .UseSnakeCaseNamingConvention();
```

### Uygulamalar

| C# Adı | PostgreSQL Adı |
|--------|----------------|
| `Merchant` | `merchants` |
| `Transaction` | `transactions` |
| `MerchantId` | `merchant_id` |
| `CreatedAt` | `created_at` |
| `IsActive` | `is_active` |
| `PK_Merchants` | `pk_merchants` |
| `FK_Transactions_Merchants` | `fk_transactions_merchants_merchant_id` |

### Migration Oluşturma

```bash
cd src/Payment.Api
dotnet ef migrations add MigrationName --project ../Payment.Infrastructure --startup-project .
```

### Migration Uygulama (Lokal)

```bash
dotnet ef database update --project ../Payment.Infrastructure --startup-project . \
  --connection "Host=localhost;Port=5433;Database=paymentdb;Username=postgres;Password=postgres"
```

## Önemli Notlar

1. Configuration dosyalarında `ToTable()` veya `HasColumnName()` **kullanmayın** - naming convention otomatik olarak dönüştürür.
2. Owned Types için de naming convention otomatik uygulanır.
3. `DesignTimeDbContextFactory` migration oluşturulurken naming convention'ın uygulanmasını garantiler.

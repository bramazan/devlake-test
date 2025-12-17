using Microsoft.EntityFrameworkCore;
using Payment.Application.Interfaces;
using Payment.Domain.Common;
using Payment.Domain.Entities;
using Payment.Infrastructure.Saga;

namespace Payment.Infrastructure.Persistence;

public class ApplicationDbContext : DbContext, IAppDbContext
{
    private readonly IDomainEventDispatcher? _domainEventDispatcher;

    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }
    
    public ApplicationDbContext(
        DbContextOptions<ApplicationDbContext> options,
        IDomainEventDispatcher domainEventDispatcher)
        : base(options)
    {
        _domainEventDispatcher = domainEventDispatcher;
    }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        // Apply snake_case naming convention for all tables and columns
        // This is called after DI configuration, so we use ConfigureConventions
        base.OnConfiguring(optionsBuilder);
    }

    protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
    {
        // Snake case naming is applied via UseSnakeCaseNamingConvention() in DI/DesignTimeFactory
        base.ConfigureConventions(configurationBuilder);
    }

    public DbSet<Merchant> Merchants => Set<Merchant>();
    public DbSet<Transaction> Transactions => Set<Transaction>();
    public DbSet<Buyer> Buyers => Set<Buyer>();
    public DbSet<Address> Addresses => Set<Address>();
    public DbSet<BasketItem> BasketItems => Set<BasketItem>();
    public DbSet<InstallmentInfo> InstallmentInfos => Set<InstallmentInfo>();
    public DbSet<InstallmentOption> InstallmentOptions => Set<InstallmentOption>();

    // Connector & Configuration
    public DbSet<Bank> Banks => Set<Bank>();
    public DbSet<Connector> Connectors => Set<Connector>();
    public DbSet<ConnectorConfiguration> ConnectorConfigurations => Set<ConnectorConfiguration>();
    public DbSet<Bin> Bins => Set<Bin>();
    public DbSet<RoutingRule> RoutingRules => Set<RoutingRule>();
    public DbSet<CommissionRate> CommissionRates => Set<CommissionRate>();
    public DbSet<Payment.Domain.Entities.WebhookOutboxMessage> WebhookOutboxMessages => Set<Payment.Domain.Entities.WebhookOutboxMessage>();
    public DbSet<Refund> Refunds => Set<Refund>();
    public DbSet<Capture> Captures => Set<Capture>();
    public DbSet<PaymentSagaState> PaymentSagaStates => Set<PaymentSagaState>();


    public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        // Domain Events dispatch (SaveChanges öncesi)
        if (_domainEventDispatcher != null)
        {
            var entities = ChangeTracker.Entries<BaseEntity>()
                .Where(e => e.Entity.DomainEvents.Any())
                .Select(e => e.Entity)
                .ToList();

            var domainEvents = entities
                .SelectMany(e => e.DomainEvents)
                .ToList();

            // Event'leri temizle
            entities.ForEach(e => e.ClearDomainEvents());

            // Event'leri dispatch et
            await _domainEventDispatcher.DispatchEventsAsync(domainEvents, cancellationToken);
        }

        return await base.SaveChangesAsync(cancellationToken);
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);

        // Transaction configuration moved to TransactionConfiguration.cs

        modelBuilder.Entity<InstallmentInfo>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasIndex(e => new { e.BinPrefix, e.BankCode });
            entity.Property(e => e.BinPrefix).HasMaxLength(8).IsRequired();
            entity.Property(e => e.BankCode).HasMaxLength(20).IsRequired();
            entity.Property(e => e.BankName).HasMaxLength(100).IsRequired();
            entity.Property(e => e.CardType).HasConversion<string>().HasMaxLength(20);
            entity.Property(e => e.CardAssociation).HasConversion<string>().HasMaxLength(20);
            entity.HasMany(e => e.InstallmentOptions)
                .WithOne()
                .HasForeignKey(o => o.InstallmentInfoId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<InstallmentOption>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.InterestRate).HasColumnType("decimal(5,2)");
            entity.Property(e => e.CommissionRate).HasColumnType("decimal(5,2)");
        });

        // Bank configuration
        modelBuilder.Entity<Bank>(entity =>
        {
            entity.HasKey(e => e.BankId);
            entity.Property(e => e.BankId).ValueGeneratedNever(); // Not auto-generated
            entity.HasIndex(e => e.Code).IsUnique();
            entity.Property(e => e.Name).HasMaxLength(100).IsRequired();
            entity.Property(e => e.Code).HasMaxLength(20).IsRequired();
            entity.Property(e => e.LogoUrl).HasMaxLength(500);
        });

        // Connector configuration
        modelBuilder.Entity<Connector>(entity =>
        {
            entity.HasKey(e => e.ConnectorId);
            entity.Property(e => e.ConnectorId).ValueGeneratedNever(); // Not auto-generated
            entity.HasIndex(e => e.Name).IsUnique();
            entity.Property(e => e.Name).HasMaxLength(100).IsRequired();
            entity.Property(e => e.Type).HasConversion<string>().HasMaxLength(50);
            entity.Property(e => e.SupportedFeatures).HasColumnType("jsonb");

            entity.HasOne(e => e.Bank)
                .WithMany()
                .HasForeignKey(e => e.BankId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // ConnectorConfiguration configuration
        modelBuilder.Entity<ConnectorConfiguration>(entity =>
        {
            entity.HasKey(e => e.ConfigurationId);
            entity.Property(e => e.ConfigurationId).ValueGeneratedNever(); // GUID, not auto-generated
            entity.HasIndex(e => new { e.ConnectorId, e.Name }).IsUnique();
            entity.Property(e => e.Name).HasMaxLength(100).IsRequired();
            entity.Property(e => e.Mode).HasMaxLength(20).IsRequired();
            entity.Property(e => e.BaseUrl).HasMaxLength(500).IsRequired();
            entity.Property(e => e.ExtraCredentials).HasColumnType("jsonb");

            // Configure SecretValue as owned type
            entity.OwnsOne(e => e.ClientId, secret =>
            {
                secret.Property(s => s.Value).IsRequired(false);
            });
            entity.OwnsOne(e => e.ClientSecret, secret =>
            {
                secret.Property(s => s.Value).IsRequired(false);
            });
            entity.OwnsOne(e => e.ApiKey, secret =>
            {
                secret.Property(s => s.Value).IsRequired(false);
            });
            entity.OwnsOne(e => e.StoreKey, secret =>
            {
                secret.Property(s => s.Value).IsRequired(false);
            });

            entity.HasOne(e => e.Connector)
                .WithMany()
                .HasForeignKey(e => e.ConnectorId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // PaymentSagaState configuration
        modelBuilder.Entity<PaymentSagaState>(entity =>
        {
            entity.HasKey(e => e.CorrelationId);
            entity.Property(e => e.CurrentState).HasMaxLength(64).IsRequired();
            entity.Property(e => e.Currency).HasMaxLength(3).IsRequired();
            entity.Property(e => e.RowVersion).IsRowVersion();
        });

        base.OnModelCreating(modelBuilder);
    }
}

using Microsoft.EntityFrameworkCore;
using Payment.Application.Interfaces;
using Payment.Domain.Common;
using Payment.Domain.Entities;
using Payment.Infrastructure.Saga;

namespace Payment.Infrastructure.Persistence;

public class ApplicationDbContext : DbContext, IAppDbContext
{
    private readonly IDomainEventDispatcher? _domainEventDispatcher;
    private readonly IEncryptionService? _encryptionService;

    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }
    
    public ApplicationDbContext(
        DbContextOptions<ApplicationDbContext> options,
        IDomainEventDispatcher domainEventDispatcher,
        IEncryptionService? encryptionService = null)
        : base(options)
    {
        _domainEventDispatcher = domainEventDispatcher;
        _encryptionService = encryptionService;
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

    // Connector & Configuration
    public DbSet<Bank> Banks => Set<Bank>();
    public DbSet<Connector> Connectors => Set<Connector>();
    public DbSet<ConnectorConfiguration> ConnectorConfigurations => Set<ConnectorConfiguration>();
    public DbSet<BinCode> BinCodes => Set<BinCode>();
    public DbSet<RoutingRule> RoutingRules => Set<RoutingRule>();
    public DbSet<MerchantCommissionRate> MerchantCommissionRates => Set<MerchantCommissionRate>();
    public DbSet<BankCommissionRate> BankCommissionRates => Set<BankCommissionRate>();
    public DbSet<Refund> Refunds => Set<Refund>();
    public DbSet<Capture> Captures => Set<Capture>();
    public DbSet<PaymentSagaState> PaymentSagaStates => Set<PaymentSagaState>();
    public DbSet<TransactionSplit> TransactionSplits => Set<TransactionSplit>();
    public DbSet<City> Cities => Set<City>();
    public DbSet<Currency> Currencies => Set<Currency>();
    public DbSet<TransactionDetails> TransactionDetails => Set<TransactionDetails>();
    public DbSet<Card> Cards => Set<Card>();
    public DbSet<TransactionHistory> TransactionHistories => Set<TransactionHistory>();
    public DbSet<ApiLog> ApiLogs => Set<ApiLog>();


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


        // PaymentSagaState configuration
        modelBuilder.Entity<PaymentSagaState>(entity =>
        {
            entity.HasKey(e => e.CorrelationId);
            entity.Property(e => e.CurrentState).HasMaxLength(64).IsRequired();
            entity.Property(e => e.Currency).HasMaxLength(3).IsRequired();
            entity.Property(e => e.RowVersion).IsRowVersion();
        });

        // TransactionSplit configuration
        modelBuilder.Entity<TransactionSplit>(entity =>
        {
            entity.ToTable("transaction_splits");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.PlatformAmount).HasColumnType("decimal(19,4)");
            entity.Property(e => e.SubMerchantAmount).HasColumnType("decimal(19,4)");
            entity.Property(e => e.RemainingAmount).HasColumnType("decimal(19,4)");
            entity.HasIndex(e => e.TransactionId);
        });

        // SplitRules configuration removed - feature not in DBML

        base.OnModelCreating(modelBuilder);
    }
}

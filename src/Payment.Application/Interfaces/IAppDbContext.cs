using Microsoft.EntityFrameworkCore;
using Payment.Domain.Entities;

namespace Payment.Application.Interfaces;

public interface IAppDbContext
{
    DbSet<Merchant> Merchants { get; }
    DbSet<Transaction> Transactions { get; }
    DbSet<Bin> Bins { get; }
    DbSet<InstallmentInfo> InstallmentInfos { get; }
    DbSet<InstallmentOption> InstallmentOptions { get; }
    DbSet<WebhookOutboxMessage> WebhookOutboxMessages { get; }
    DbSet<Refund> Refunds { get; }
    DbSet<Dispute> Disputes { get; }
    DbSet<Capture> Captures { get; }
    DbSet<Settlement> Settlements { get; }
    DbSet<SettlementItem> SettlementItems { get; }
    DbSet<CommissionRate> CommissionRates { get; }
    DbSet<TransactionSplit> TransactionSplits { get; }
    DbSet<DeadLetterMessage> DeadLetterMessages { get; }
    DbSet<PaymentLink> PaymentLinks { get; }
    DbSet<Connector> Connectors { get; }
    
    
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
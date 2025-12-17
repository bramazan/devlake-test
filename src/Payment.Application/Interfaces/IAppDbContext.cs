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
    DbSet<Capture> Captures { get; }
    
    
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
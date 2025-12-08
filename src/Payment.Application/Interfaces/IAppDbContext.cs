using Microsoft.EntityFrameworkCore;
using Payment.Domain.Entities;

namespace Payment.Application.Interfaces;

public interface IAppDbContext
{
    DbSet<Merchant> Merchants { get; }
    DbSet<Transaction> Transactions { get; }
    DbSet<BinInfo> BinInfos { get; }
    DbSet<InstallmentInfo> InstallmentInfos { get; }
    DbSet<InstallmentOption> InstallmentOptions { get; }
    
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
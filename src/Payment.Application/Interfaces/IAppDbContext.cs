using Microsoft.EntityFrameworkCore;
using Payment.Domain.Entities;

namespace Payment.Application.Interfaces;

public interface IAppDbContext
{
    DbSet<Merchant> Merchants { get; }
    DbSet<Transaction> Transactions { get; }
    DbSet<BinCode> BinCodes { get; }
    DbSet<InstallmentInfo> InstallmentInfos { get; }
    DbSet<Refund> Refunds { get; }
    DbSet<Capture> Captures { get; }
    DbSet<MerchantCommissionRate> MerchantCommissionRates { get; }
    DbSet<BankCommissionRate> BankCommissionRates { get; }
    DbSet<TransactionSplit> TransactionSplits { get; }
    DbSet<Connector> Connectors { get; }
    DbSet<ConnectorConfiguration> ConnectorConfigurations { get; }
    DbSet<Address> Addresses { get; }
    DbSet<Buyer> Buyers { get; }
    DbSet<Card> Cards { get; }
    DbSet<TransactionHistory> TransactionHistories { get; }
    DbSet<City> Cities { get; }
    DbSet<Currency> Currencies { get; }
    DbSet<TransactionDetails> TransactionDetails { get; }
    DbSet<BasketItem> BasketItems { get; }
    DbSet<ApiLog> ApiLogs { get; }
    
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
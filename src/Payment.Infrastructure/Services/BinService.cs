using Payment.Domain.Entities;
using Payment.Domain.Enums;
using Payment.Domain.Interfaces;

namespace Payment.Infrastructure.Services;

public class BinService : IBinService
{
    public Task<BinInfo?> GetBinInfoAsync(string binNumber, CancellationToken cancellationToken = default)
    {
        // Dummy data implementation
        // In a real scenario, this would query the database or an external service
        
        if (string.IsNullOrWhiteSpace(binNumber) || binNumber.Length < 6)
        {
            return Task.FromResult<BinInfo?>(null);
        }

        // Simulate finding a BIN
        var binInfo = new BinInfo
        {
            BinNumber = binNumber,
            BankName = "Garanti BBVA",
            BankCode = "0062",
            CardType = CardType.Credit,
            CardAssociation = CardAssociation.MasterCard,
            CardBrand = CardBrand.Bonus,
            IsCommercial = false
        };

        return Task.FromResult<BinInfo?>(binInfo);
    }
}
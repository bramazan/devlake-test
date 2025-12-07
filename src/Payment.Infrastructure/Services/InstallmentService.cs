using Payment.Domain.Entities;
using Payment.Domain.Enums;
using Payment.Domain.Interfaces;
using Payment.Domain.ValueObjects;

namespace Payment.Infrastructure.Services;

public class InstallmentService : IInstallmentService
{
    public Task<InstallmentInfo> GetInstallmentsAsync(string binNumber, Money price, CancellationToken cancellationToken = default)
    {
        // Dummy implementation for now
        var installmentInfo = new InstallmentInfo
        {
            BinNumber = binNumber,
            Price = price,
            CardType = CardType.Credit,
            CardAssociation = CardAssociation.MasterCard,
            CardBrand = CardBrand.World,
            BankName = "VakıfBank",
            BankCode = "0015",
            Force3ds = true,
            IsCommercial = true,
            InstallmentOptions = new List<InstallmentOption>
            {
                new InstallmentOption
                {
                    InstallmentNumber = 1,
                    InstallmentPrice = price,
                    TotalPrice = price
                },
                new InstallmentOption
                {
                    InstallmentNumber = 3,
                    InstallmentPrice = new Money(price.Amount / 3, price.Currency),
                    TotalPrice = price
                },
                new InstallmentOption
                {
                    InstallmentNumber = 6,
                    InstallmentPrice = new Money(price.Amount / 6, price.Currency),
                    TotalPrice = price
                }
            }
        };

        return Task.FromResult(installmentInfo);
    }
}
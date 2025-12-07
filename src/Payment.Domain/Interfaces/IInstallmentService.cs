using Payment.Domain.Entities;
using Payment.Domain.ValueObjects;

namespace Payment.Domain.Interfaces;

public interface IInstallmentService
{
    Task<InstallmentInfo> GetInstallmentsAsync(string binNumber, Money price, CancellationToken cancellationToken = default);
}
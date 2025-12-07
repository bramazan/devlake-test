using Payment.Domain.Entities;

namespace Payment.Domain.Interfaces;

public interface IBinService
{
    Task<BinInfo?> GetBinInfoAsync(string binNumber, CancellationToken cancellationToken = default);
}
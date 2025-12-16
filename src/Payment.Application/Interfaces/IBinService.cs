using Payment.Contract.Common;
using Payment.Domain.Common;

namespace Payment.Application.Interfaces;

public interface IBinService
{
    Task<Result<BinDto>> GetBinInfoAsync(string binCode, CancellationToken cancellationToken = default);
}

public class BinDto
{
    public string BinCode { get; set; } = default!;
    public string BankCode { get; set; } = default!;
    public string BankName { get; set; } = default!;
    public string CardBrand { get; set; } = default!;
    public string CardType { get; set; } = default!;
    public bool IsCommercial { get; set; }
    public bool IsTurkish { get; set; }
}

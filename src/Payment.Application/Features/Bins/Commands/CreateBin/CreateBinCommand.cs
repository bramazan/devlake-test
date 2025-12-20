using MediatR;
using Payment.Contract.Common;

namespace Payment.Application.Features.Bins.Commands.CreateBin;

public record CreateBinCommand(
    long BinRangeMin,
    long BinRangeMax,
    string BankCode,
    string CardBrand,
    string CardType,
    bool IsCommercial,
    bool IsTurkish
) : IRequest<Result<Guid>>;

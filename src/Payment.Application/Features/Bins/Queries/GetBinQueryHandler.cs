using MediatR;
using Payment.Contract.Common;
using Payment.Contract.V1.Bins;
using Payment.Domain.Interfaces;

namespace Payment.Application.Features.Bins.Queries;

public class GetBinQueryHandler : IRequestHandler<GetBinQuery, Result<BinResponse>>
{
    private readonly IBinService _binService;

    public GetBinQueryHandler(IBinService binService)
    {
        _binService = binService;
    }

    public async Task<Result<BinResponse>> Handle(GetBinQuery request, CancellationToken cancellationToken)
    {
        var binInfo = await _binService.GetBinInfoAsync(request.BinNumber, cancellationToken);

        if (binInfo == null)
        {
            return Result<BinResponse>.Failure("Bin not found.");
        }

        var response = new BinResponse(
            binInfo.BinNumber,
            binInfo.BankName,
            binInfo.BankCode,
            binInfo.CardType,
            binInfo.CardAssociation,
            binInfo.CardBrand,
            binInfo.IsCommercial
        );

        return Result<BinResponse>.Success(response);
    }
}
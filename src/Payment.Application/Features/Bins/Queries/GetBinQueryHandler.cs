using MediatR;
using Payment.Application.Interfaces;
using Payment.Contract.Common;
using Payment.Contract.V1.Bins;
using Payment.Domain.Enums;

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
        var result = await _binService.GetBinInfoAsync(request.BinNumber, cancellationToken);

        if (!result.IsSuccess)
        {
            return Result<BinResponse>.Failure(result.Error ?? "Unknown error", result.ErrorCode ?? "UNKNOWN", result.ErrorCategory ?? "SYSTEM");
        }

        var binDto = result.Value!;

        // Parse Enums
        if (!Enum.TryParse<CardType>(binDto.CardType, true, out var cardType)) 
            cardType = CardType.Credit; 

        var brandStr = binDto.CardBrand;
        if (brandStr.Equals("Master", StringComparison.OrdinalIgnoreCase)) brandStr = "MasterCard";

        if (!Enum.TryParse<CardAssociation>(brandStr, true, out var cardAssociation)) 
            cardAssociation = CardAssociation.Visa; 

        var cardBrand = CardBrand.Other; 

        var response = new BinResponse(
            binDto.BinCode,
            binDto.BankName,
            binDto.BankCode,
            cardType,
            cardAssociation,
            cardBrand,
            binDto.IsCommercial
        );

        return Result<BinResponse>.Success(response);
    }
}
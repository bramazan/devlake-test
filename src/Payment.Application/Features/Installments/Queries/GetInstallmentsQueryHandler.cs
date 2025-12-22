using MediatR;
using Payment.Contract.Common;
using Payment.Contract.V1.Installments;
using Payment.Domain.Interfaces;
using Payment.Domain.ValueObjects;
using Payment.Domain.Enums;

namespace Payment.Application.Features.Installments.Queries;

public class GetInstallmentsQueryHandler : IRequestHandler<GetInstallmentsQuery, Result<InstallmentResponse>>
{
    private readonly IInstallmentService _installmentService;

    public GetInstallmentsQueryHandler(IInstallmentService installmentService)
    {
        _installmentService = installmentService;
    }

    public async Task<Result<InstallmentResponse>> Handle(GetInstallmentsQuery request, CancellationToken cancellationToken)
    {
        var price = new Money(request.Price, request.Currency);
        var result = await _installmentService.GetInstallmentsAsync(request.BinNumber, price, cancellationToken);

        if (result == null)
        {
            return Result<InstallmentResponse>.Failure("Installments not found for this BIN.", "Installment.NotFound", "NotFound");
        }

        var responseOptions = result.InstallmentOptions.Select(opt => new InstallmentOptionResponse(
            opt.InstallmentNumber,
            opt.InstallmentPrice.Amount,
            opt.TotalPrice.Amount
        )).ToList();

        // CardBrand mapping (if needed, defaulting to None or parsing CardAssociation)
        var cardBrand = CardBrand.Other;

        var response = new InstallmentResponse(
            result.BinNumber,
            request.Price,
            request.Currency,
            result.BankName,
            result.BankCode,
            result.CardType,
            result.CardAssociation,
            cardBrand,
            result.Force3ds,
            result.IsCommercial,
            responseOptions
        );

        return Result<InstallmentResponse>.Success(response);
    }
}
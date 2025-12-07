using MediatR;
using Payment.Contract.Common;
using Payment.Contract.V1.Installments;
using Payment.Domain.Interfaces;
using Payment.Domain.ValueObjects;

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
        var installmentInfo = await _installmentService.GetInstallmentsAsync(request.BinNumber, request.Price, cancellationToken);

        if (installmentInfo == null)
        {
            return Result<InstallmentResponse>.Failure("Installment options not found.");
        }

        var response = new InstallmentResponse(
            installmentInfo.BinNumber,
            installmentInfo.Price.Amount,
            installmentInfo.Price.Currency,
            installmentInfo.CardType,
            installmentInfo.CardAssociation,
            installmentInfo.CardBrand,
            installmentInfo.BankName,
            installmentInfo.BankCode,
            installmentInfo.Force3ds,
            installmentInfo.IsCommercial,
            installmentInfo.InstallmentOptions.Select(o => new Contract.V1.Installments.InstallmentOption(
                o.InstallmentNumber,
                o.InstallmentPrice.Amount,
                o.TotalPrice.Amount
            )).ToList()
        );

        return Result<InstallmentResponse>.Success(response);
    }
}
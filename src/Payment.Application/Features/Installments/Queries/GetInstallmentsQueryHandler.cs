using MediatR;
using Payment.Contract.Common;
using Payment.Contract.V1.Installments;
using Payment.Domain.Interfaces;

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
        var installmentResult = await _installmentService.GetInstallmentsAsync(request.BinNumber, request.Price, cancellationToken);

        if (installmentResult == null)
        {
            return Result<InstallmentResponse>.Failure("Installment options not found.");
        }

        var response = new InstallmentResponse(
            installmentResult.BinNumber,
            installmentResult.Price.Amount,
            installmentResult.Price.Currency,
            installmentResult.CardType,
            installmentResult.CardAssociation,
            installmentResult.CardBrand,
            installmentResult.BankName,
            installmentResult.BankCode,
            installmentResult.Force3ds,
            installmentResult.IsCommercial,
            installmentResult.InstallmentOptions.Select(o => new Contract.V1.Installments.InstallmentOption(
                o.InstallmentNumber,
                o.InstallmentPrice.Amount,
                o.TotalPrice.Amount
            )).ToList()
        );

        return Result<InstallmentResponse>.Success(response);
    }
}
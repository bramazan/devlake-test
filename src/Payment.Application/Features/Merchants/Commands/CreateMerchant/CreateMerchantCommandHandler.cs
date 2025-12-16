using MediatR;
using Payment.Application.Interfaces;
using Payment.Contract.Common;
using Payment.Contract.V1.Merchants;
using Payment.Domain.Entities;
using Payment.Domain.ValueObjects;
using Payment.Domain.Enums;

namespace Payment.Application.Features.Merchants.Commands.CreateMerchant;

public class CreateMerchantCommandHandler : IRequestHandler<CreateMerchantCommand, Result<MerchantResponse>>
{
    private readonly IAppDbContext _dbContext;

    public CreateMerchantCommandHandler(IAppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<Result<MerchantResponse>> Handle(CreateMerchantCommand command, CancellationToken cancellationToken)
    {
        var request = command.Request;

        // Note: TCKN Validation should be in Validator or here. 
        // We rely on FluentValidation (PipelineBehavior) to validate request values before reaching handler.

        var address = new AddressInfo(
            request.City,
            request.District,
            "TUR", // Default country
            null, // PostalCode missing in CreateMerchantRequest
            request.Address
        );

        var merchant = new Merchant(
            request.Name,
            request.TaxId,
            request.Mcc,
            request.Email,
            request.ContactPhone,
            address,
            request.IsMarketplace,
            request.Url
        );

        _dbContext.Merchants.Add(merchant);
        await _dbContext.SaveChangesAsync(cancellationToken);

        var response = new MerchantResponse(
            merchant.Id,
            merchant.Name,
            merchant.TaxId,
            merchant.Mcc,
            merchant.Email,
            merchant.ContactPhone,
            merchant.Address.City,
            merchant.Address.District,
            merchant.Address.AddressLine,
            merchant.IsMarketplace,
            merchant.Url,
            merchant.Settings,
            (int)merchant.Status,
            merchant.IsActive,
            merchant.CreatedAt,
            merchant.UpdatedAt
        );

        return Result<MerchantResponse>.Success(response);
    }
}
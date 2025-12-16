using MediatR;
using Microsoft.EntityFrameworkCore;
using Payment.Application.Interfaces;
using Payment.Contract.Common;
using Payment.Contract.V1.Merchants;
using Payment.Domain.Enums;
using Payment.Domain.ValueObjects;

namespace Payment.Application.Features.Merchants.Commands.UpdateMerchant;

public class UpdateMerchantCommandHandler : IRequestHandler<UpdateMerchantCommand, Result<MerchantResponse>>
{
    private readonly IAppDbContext _dbContext;

    public UpdateMerchantCommandHandler(IAppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<Result<MerchantResponse>> Handle(UpdateMerchantCommand command, CancellationToken cancellationToken)
    {
        var request = command.Request;

        var merchant = await _dbContext.Merchants
            .FirstOrDefaultAsync(m => m.Id == request.Id, cancellationToken);

        if (merchant == null)
        {
            return Result<MerchantResponse>.Failure("Merchant not found.");
        }

        var address = new AddressInfo(
            request.City,
            request.District,
            "TUR",
            null,
            request.Address
        );

        merchant.Update(
            request.Name,
            request.Email,
            request.ContactPhone,
            address,
            request.Url,
            request.Settings,
            request.IsActive,
            (MerchantStatus)request.Status
        );

        _dbContext.Merchants.Update(merchant);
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
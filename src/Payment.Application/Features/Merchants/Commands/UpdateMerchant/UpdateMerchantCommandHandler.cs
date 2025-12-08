using MediatR;
using Microsoft.EntityFrameworkCore;
using Payment.Application.Interfaces;
using Payment.Contract.Common;
using Payment.Contract.V1.Merchants;
using Payment.Domain.Enums;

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

        merchant.Update(
            request.Name,
            request.TaxId,
            request.Email,
            request.ContactPhone,
            request.Address,
            (MerchantStatus)request.Status,
            request.IsActive,
            request.Settings
        );

        _dbContext.Merchants.Update(merchant);
        await _dbContext.SaveChangesAsync(cancellationToken);

        var response = new MerchantResponse(
            merchant.Id,
            merchant.Name,
            merchant.TaxId,
            merchant.Email,
            merchant.ContactPhone,
            merchant.Address,
            (int)merchant.Status,
            merchant.IsActive,
            merchant.Settings,
            merchant.CreatedAt,
            merchant.UpdatedAt
        );

        return Result<MerchantResponse>.Success(response);
    }
}
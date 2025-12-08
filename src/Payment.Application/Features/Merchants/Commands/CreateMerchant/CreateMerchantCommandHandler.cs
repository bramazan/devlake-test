using MediatR;
using Payment.Application.Interfaces;
using Payment.Contract.Common;
using Payment.Contract.V1.Merchants;
using Payment.Domain.Entities;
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

        var merchant = new Merchant(
            request.Name,
            request.TaxId,
            request.Email,
            request.ContactPhone,
            request.Address,
            (MerchantStatus)request.Status,
            request.IsActive,
            request.Settings
        );

        _dbContext.Merchants.Add(merchant);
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
using MediatR;
using Microsoft.EntityFrameworkCore;
using Payment.Application.Interfaces;
using Payment.Contract.Common;
using Payment.Contract.V1.Merchants;

namespace Payment.Application.Features.Merchants.Queries.GetMerchantById;

public class GetMerchantByIdQueryHandler : IRequestHandler<GetMerchantByIdQuery, Result<MerchantResponse>>
{
    private readonly IAppDbContext _dbContext;

    public GetMerchantByIdQueryHandler(IAppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<Result<MerchantResponse>> Handle(GetMerchantByIdQuery request, CancellationToken cancellationToken)
    {
        var merchant = await _dbContext.Merchants
            .FirstOrDefaultAsync(m => m.Id == request.Id, cancellationToken);

        if (merchant == null)
        {
            return Result<MerchantResponse>.Failure("Merchant not found.");
        }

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
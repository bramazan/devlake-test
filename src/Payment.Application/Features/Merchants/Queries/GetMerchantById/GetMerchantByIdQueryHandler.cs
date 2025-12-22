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
            .Include(m => m.Address)
            .FirstOrDefaultAsync(m => m.Id == request.Id, cancellationToken);

        if (merchant == null)
        {
            return Result<MerchantResponse>.Failure("Merchant not found.");
        }

        var response = new MerchantResponse(
            merchant.Id,
            merchant.Name,
            merchant.TaxId,
            null, // Mcc removed
            null, // Email removed
            null, // ContactPhone removed
            merchant.Address?.CityCode,
            null, // District removed
            merchant.Address?.AddressLine,
            merchant.IsMarketplace,
            null, // Url removed
            null, // Settings removed
            merchant.IsActive ? 1 : 0,
            merchant.IsActive,
            merchant.CreatedAt,
            merchant.UpdatedAt
        );

        return Result<MerchantResponse>.Success(response);
    }
}
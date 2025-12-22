using MediatR;
using Microsoft.EntityFrameworkCore;
using Payment.Application.Interfaces;
using Payment.Contract.Common;
using Payment.Contract.V1.Merchants;

namespace Payment.Application.Features.Merchants.Queries.GetMerchants;

public class GetMerchantsQueryHandler : IRequestHandler<GetMerchantsQuery, Result<List<MerchantResponse>>>
{
    private readonly IAppDbContext _dbContext;

    public GetMerchantsQueryHandler(IAppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<Result<List<MerchantResponse>>> Handle(GetMerchantsQuery request, CancellationToken cancellationToken)
    {
        var merchants = await _dbContext.Merchants
            .Include(m => m.Address)
            .ToListAsync(cancellationToken);

        var response = merchants.Select(merchant => new MerchantResponse(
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
        )).ToList();

        return Result<List<MerchantResponse>>.Success(response);
    }
}
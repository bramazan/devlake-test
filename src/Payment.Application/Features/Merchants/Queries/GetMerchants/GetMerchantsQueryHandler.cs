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
        var merchants = await _dbContext.Merchants.ToListAsync(cancellationToken);

        var response = merchants.Select(merchant => new MerchantResponse(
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
        )).ToList();

        return Result<List<MerchantResponse>>.Success(response);
    }
}
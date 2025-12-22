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

        // Create Address entity first
        var address = new Address(
            AddressType.Merchant,
            request.City, // CityCode
            request.Address, // AddressLine
            request.Name // ContactName
        );
        
        _dbContext.Addresses.Add(address);
        await _dbContext.SaveChangesAsync(cancellationToken);

        var merchant = new Merchant(
            request.Name,
            request.TaxId,
            request.IsMarketplace,
            addressId: address.Id
        );

        _dbContext.Merchants.Add(merchant);
        await _dbContext.SaveChangesAsync(cancellationToken);

        var response = new MerchantResponse(
            merchant.Id,
            merchant.Name,
            merchant.TaxId,
            null, // Mcc removed
            null, // Email removed
            null, // ContactPhone removed
            address.CityCode,
            null, // District removed
            address.AddressLine,
            merchant.IsMarketplace,
            null, // Url removed
            null, // Settings removed
            merchant.IsActive ? 1 : 0, // Status simplified to IsActive
            merchant.IsActive,
            merchant.CreatedAt,
            merchant.UpdatedAt
        );

        return Result<MerchantResponse>.Success(response);
    }
}
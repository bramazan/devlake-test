using MediatR;
using Microsoft.EntityFrameworkCore;
using Payment.Application.Interfaces;
using Payment.Contract.Common;
using Payment.Contract.V1.Merchants;
using Payment.Domain.Entities;
using Payment.Domain.Enums;

namespace Payment.Application.Features.Merchants.Commands.CreateSubMerchant;

public class CreateSubMerchantCommandHandler : IRequestHandler<CreateSubMerchantCommand, Result<MerchantResponse>>
{
    private readonly IAppDbContext _dbContext;

    public CreateSubMerchantCommandHandler(IAppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<Result<MerchantResponse>> Handle(CreateSubMerchantCommand command, CancellationToken cancellationToken)
    {
        var request = command.Request;
        
        var parent = await _dbContext.Merchants
            .Include(m => m.Parent)
            .ThenInclude(p => p!.Parent)
            .FirstOrDefaultAsync(m => m.Id == command.ParentId, cancellationToken);

        if (parent == null)
        {
            return Result<MerchantResponse>.Failure("Parent merchant not found", "Merchants.ParentNotFound", ErrorCategories.NotFound);
        }

        // Depth Validation
        int depth = 0;
        var current = parent;
        while (current.Parent != null)
        {
            depth++;
            current = current.Parent;
            if (depth >= 2) break;
        }

        if (depth >= 2)
        {
            return Result<MerchantResponse>.Failure("Maximum hierarchy depth of 3 exceeded", "Merchants.MaxDepthExceeded", ErrorCategories.Validation);
        }

        // Create Address entity
        var address = new Address(
            AddressType.Merchant,
            request.City,
            request.Address,
            request.Name
        );
        
        _dbContext.Addresses.Add(address);
        await _dbContext.SaveChangesAsync(cancellationToken);

        var merchant = new Merchant(
            request.Name,
            request.TaxId,
            false, // Sub-merchants are not marketplaces
            addressId: address.Id,
            parentId: command.ParentId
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
            merchant.IsActive ? 1 : 0,
            merchant.IsActive,
            merchant.CreatedAt,
            merchant.UpdatedAt,
            merchant.ParentId
        );

        return Result<MerchantResponse>.Success(response);
    }
}

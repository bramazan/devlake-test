using MediatR;
using Microsoft.EntityFrameworkCore;
using Payment.Application.Interfaces;
using Payment.Contract.Common;
using Payment.Contract.V1.Merchants;
using Payment.Domain.Entities;
using Payment.Domain.ValueObjects;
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
            .ThenInclude(p => p.Parent) // Load up to 2 levels up to check depth
            .FirstOrDefaultAsync(m => m.Id == command.ParentId, cancellationToken);

        if (parent == null)
        {
            return Result<MerchantResponse>.Failure("Parent merchant not found", "Merchants.ParentNotFound", ErrorCategories.NotFound);
        }

        // Depth Validation
        // Limit: 3 levels (Root -> Sub -> SubSub)
        // Depth 0: Root
        // Depth 1: Sub
        // Depth 2: SubSub
        // We cannot add child to Depth 2.
        
        int depth = 0;
        var current = parent;
        while (current.Parent != null)
        {
            depth++;
            current = current.Parent;
            if (depth >= 2) break; // Optimization
        }

        if (depth >= 2)
        {
            return Result<MerchantResponse>.Failure("Maximum hierarchy depth of 3 exceeded", "Merchants.MaxDepthExceeded", ErrorCategories.Validation);
        }

        // Circular Dependency Prevention (Implicit by only adding new nodes, but if we allowed linking existing nodes we would need checks)
        // Since we create a NEW merchant, it cannot be an ancestor of Parent.

        var address = new AddressInfo(
            request.City,
            request.District,
            "TUR",
            null,
            request.Address
        );

        var merchant = new Merchant(
            request.Name,
            request.TaxId,
            request.Mcc,
            request.Email,
            request.ContactPhone,
            address,
            false, // Sub-merchants are not marketplaces by default
            request.Url,
            null,
            command.ParentId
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
            merchant.UpdatedAt,
            merchant.ParentId
        );

        return Result<MerchantResponse>.Success(response);
    }
}

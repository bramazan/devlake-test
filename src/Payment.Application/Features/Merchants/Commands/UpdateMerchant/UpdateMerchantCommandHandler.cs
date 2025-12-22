using MediatR;
using Microsoft.EntityFrameworkCore;
using Payment.Application.Interfaces;
using Payment.Contract.Common;
using Payment.Contract.V1.Merchants;
using Payment.Domain.Entities;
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
            .Include(m => m.Address)
            .FirstOrDefaultAsync(m => m.Id == request.Id, cancellationToken);

        if (merchant == null)
        {
            return Result<MerchantResponse>.Failure("Merchant not found.");
        }

        // Update or create address
        if (merchant.Address != null)
        {
            merchant.Address.Update(
                request.City,
                request.Address,
                null, // contactName
                null  // postalCode
            );
        }
        else
        {
            var address = new Address(
                AddressType.Merchant,
                request.City,
                request.Address
            );
            _dbContext.Addresses.Add(address);
            merchant.SetAddress(address);
        }

        // Update merchant (simplified - no more Mcc, Email, etc.)
        merchant.Update(
            request.Name,
            null, // legalName
            null, // taxOffice
            null, // bkmMemberId
            null, // iban
            merchant.AddressId,
            request.IsActive
        );

        _dbContext.Merchants.Update(merchant);
        await _dbContext.SaveChangesAsync(cancellationToken);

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
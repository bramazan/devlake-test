using Microsoft.EntityFrameworkCore;
using Payment.Application.Interfaces;
using Payment.Domain.Entities;
using Payment.Infrastructure.Persistence;

namespace Payment.Infrastructure.Services;

public class AnonymizationService : IAnonymizationService
{
    private readonly ApplicationDbContext _context;

    public AnonymizationService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task AnonymizeMerchantAsync(Guid merchantId, CancellationToken cancellationToken = default)
    {
        var merchant = await _context.Merchants
            .FirstOrDefaultAsync(m => m.Id == merchantId, cancellationToken);

        if (merchant == null)
        {
            throw new KeyNotFoundException($"Merchant with ID {merchantId} not found.");
        }

        // Use the domain method to ensure all fields including TaxId are handled
        merchant.Anonymize();
        await _context.SaveChangesAsync(cancellationToken);
    }
}

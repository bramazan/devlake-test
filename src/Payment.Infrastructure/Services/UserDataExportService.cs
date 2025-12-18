using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;
using Payment.Application.Interfaces;
using Payment.Infrastructure.Persistence;

namespace Payment.Infrastructure.Services;

public class UserDataExportService : IUserDataExportService
{
    private readonly ApplicationDbContext _context;

    public UserDataExportService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<byte[]> ExportMerchantDataAsync(Guid merchantId, CancellationToken cancellationToken = default)
    {
        var merchant = await _context.Merchants
            .AsNoTracking()
            .Include(m => m.SplitRules)
            .FirstOrDefaultAsync(m => m.Id == merchantId, cancellationToken);

        if (merchant == null)
        {
            throw new KeyNotFoundException($"Merchant with ID {merchantId} not found.");
        }

        // Configure JSON options to handle cycles and pretty print
        var options = new JsonSerializerOptions
        {
            WriteIndented = true,
            ReferenceHandler = ReferenceHandler.IgnoreCycles,
            DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
        };

        var jsonBytes = JsonSerializer.SerializeToUtf8Bytes(merchant, options);
        return jsonBytes;
    }
}

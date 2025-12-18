using Microsoft.EntityFrameworkCore;
using Payment.Application.Interfaces;
using Payment.Domain.Entities;
using Payment.Domain.Enums;

namespace Payment.Infrastructure.Services;

public class DisputeService : IDisputeService
{
    private readonly IAppDbContext _context;
    private readonly IFileStorageService _fileStorageService;

    public DisputeService(IAppDbContext context, IFileStorageService fileStorageService)
    {
        _context = context;
        _fileStorageService = fileStorageService;
    }

    public async Task<Dispute> CreateDisputeAsync(Guid transactionId, string reason, decimal amount, DateTime? replyBy, CancellationToken cancellationToken = default)
    {
        var transaction = await _context.Transactions.FirstOrDefaultAsync(t => t.Id == transactionId, cancellationToken);
        if (transaction == null)
        {
            throw new ArgumentException($"Transaction with ID {transactionId} not found");
        }

        var dispute = new Dispute
        {
            TransactionId = transactionId,
            Amount = amount,
            Currency = transaction.Currency, // Assuming currency matches transaction
            Reason = reason,
            Status = DisputeStatus.Open,
            ReplyBy = replyBy
        };

        _context.Disputes.Add(dispute);
        await _context.SaveChangesAsync(cancellationToken);

        return dispute;
    }

    public async Task<Dispute> GetDisputeByIdAsync(Guid disputeId, CancellationToken cancellationToken = default)
    {
        var dispute = await _context.Disputes
            .Include(d => d.Transaction)
            .FirstOrDefaultAsync(d => d.Id == disputeId, cancellationToken);

        if (dispute == null)
        {
            throw new ArgumentException($"Dispute with ID {disputeId} not found");
        }

        return dispute;
    }

    public async Task<IEnumerable<Dispute>> GetDisputesByMerchantIdAsync(Guid merchantId, int page, int pageSize, CancellationToken cancellationToken = default)
    {
        return await _context.Disputes
            .Include(d => d.Transaction)
            .Where(d => d.Transaction.MerchantId == merchantId)
            .OrderByDescending(d => d.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);
    }

    public async Task UploadEvidenceAsync(Guid disputeId, Stream fileStream, string fileName, string contentType, CancellationToken cancellationToken = default)
    {
        var dispute = await GetDisputeByIdAsync(disputeId, cancellationToken);
        
        var filePath = await _fileStorageService.UploadFileAsync(fileStream, fileName, contentType, cancellationToken);
        
        dispute.EvidenceFilePath = filePath;
        dispute.EvidenceSubmittedAt = DateTime.UtcNow;
        
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task UpdateStatusAsync(Guid disputeId, DisputeStatus status, CancellationToken cancellationToken = default)
    {
        var dispute = await GetDisputeByIdAsync(disputeId, cancellationToken);
        dispute.Status = status;
        await _context.SaveChangesAsync(cancellationToken);
    }
}

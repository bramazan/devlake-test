using Payment.Domain.Entities;
using Payment.Domain.Enums;

namespace Payment.Application.Interfaces;

public interface IDisputeService
{
    Task<Dispute> CreateDisputeAsync(Guid transactionId, string reason, decimal amount, DateTime? replyBy, CancellationToken cancellationToken = default);
    Task<Dispute> GetDisputeByIdAsync(Guid disputeId, CancellationToken cancellationToken = default);
    Task<IEnumerable<Dispute>> GetDisputesByMerchantIdAsync(Guid merchantId, int page, int pageSize, CancellationToken cancellationToken = default);
    Task UploadEvidenceAsync(Guid disputeId, Stream fileStream, string fileName, string contentType, CancellationToken cancellationToken = default);
    Task UpdateStatusAsync(Guid disputeId, DisputeStatus status, CancellationToken cancellationToken = default);
}

using MediatR;
using Payment.Contract.Common;
using Payment.Contract.V1.Payments;

namespace Payment.Application.Features.Payments.Commands.CaptureTransaction;

public record CaptureTransactionCommand(
    Guid TransactionId,
    decimal? Amount,  // Null = Full capture
    string? Currency,
    string? Reason,
    Dictionary<string, string>? Metadata
) : IRequest<Result<CaptureTransactionResponse>>;

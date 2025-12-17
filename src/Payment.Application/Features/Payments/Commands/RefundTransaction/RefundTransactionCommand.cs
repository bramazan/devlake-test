using MediatR;
using Payment.Contract.Common;
using Payment.Contract.V1.Payments;

namespace Payment.Application.Features.Payments.Commands.RefundTransaction;

public record RefundTransactionCommand(
    Guid TransactionId,
    decimal? Amount,  // Null = Full refund
    string? Reason,
    Dictionary<string, string> Metadata
) : IRequest<Result<RefundTransactionResponse>>;

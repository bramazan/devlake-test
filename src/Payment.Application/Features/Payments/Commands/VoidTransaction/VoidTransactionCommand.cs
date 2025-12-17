using MediatR;
using Payment.Contract.Common;
using Payment.Contract.V1.Payments;

namespace Payment.Application.Features.Payments.Commands.VoidTransaction;

public record VoidTransactionCommand(
    Guid TransactionId,
    string? Reason,
    Dictionary<string, string> Metadata
) : IRequest<Result<VoidTransactionResponse>>;

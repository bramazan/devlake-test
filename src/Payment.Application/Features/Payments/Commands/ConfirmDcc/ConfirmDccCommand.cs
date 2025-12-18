using Payment.Contract.Common;
using MediatR;

namespace Payment.Application.Features.Payments.Commands.ConfirmDcc;

/// <summary>
/// Command to confirm or reject a DCC offer for a transaction.
/// </summary>
public record ConfirmDccCommand(Guid TransactionId, bool AcceptDcc) : IRequest<Result<bool>>;

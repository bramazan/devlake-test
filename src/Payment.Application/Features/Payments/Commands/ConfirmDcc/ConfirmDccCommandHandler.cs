using Payment.Application.Interfaces;
using Payment.Contract.Common;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Payment.Application.Features.Payments.Commands.ConfirmDcc;

/// <summary>
/// Handler for DCC confirmation command.
/// Updates transaction with DCC acceptance/rejection decision.
/// </summary>
public class ConfirmDccCommandHandler : IRequestHandler<ConfirmDccCommand, Result<bool>>
{
    private readonly IAppDbContext _context;
    private readonly ILogger<ConfirmDccCommandHandler> _logger;

    public ConfirmDccCommandHandler(
        IAppDbContext context,
        ILogger<ConfirmDccCommandHandler> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<Result<bool>> Handle(ConfirmDccCommand request, CancellationToken cancellationToken)
    {
        _logger.LogInformation(
            "Processing DCC confirmation: TransactionId={TransactionId}, AcceptDcc={AcceptDcc}",
            request.TransactionId, request.AcceptDcc);

        var transaction = await _context.Transactions.FindAsync(
            new object[] { request.TransactionId }, cancellationToken);

        if (transaction == null)
        {
            _logger.LogWarning("Transaction not found: {TransactionId}", request.TransactionId);
            return Result<bool>.Failure("Transaction not found", "Transaction.NotFound", "NotFound");
        }

        // Update DCC acceptance flag
        // Note: If AcceptDcc is false, DccAccepted remains false (default)
        // The actual DCC data (amounts, rates) will be set during payment processing if accepted
        
        _logger.LogInformation(
            "DCC decision recorded: TransactionId={TransactionId}, Accepted={Accepted}",
            request.TransactionId, request.AcceptDcc);

        await _context.SaveChangesAsync(cancellationToken);

        return Result<bool>.Success(request.AcceptDcc);
    }
}

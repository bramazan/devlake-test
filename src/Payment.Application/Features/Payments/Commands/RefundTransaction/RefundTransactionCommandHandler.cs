using MediatR;
using Microsoft.Extensions.Logging;
using Payment.Application.Interfaces;
using Payment.Contract.Common;
using Payment.Contract.V1.Payments;

namespace Payment.Application.Features.Payments.Commands.RefundTransaction;

public class RefundTransactionCommandHandler : IRequestHandler<RefundTransactionCommand, Result<RefundTransactionResponse>>
{
    private readonly IPaymentService _paymentService;
    private readonly ILogger<RefundTransactionCommandHandler> _logger;

    public RefundTransactionCommandHandler(
        IPaymentService paymentService,
        ILogger<RefundTransactionCommandHandler> logger)
    {
        _paymentService = paymentService;
        _logger = logger;
    }

    public async Task<Result<RefundTransactionResponse>> Handle(RefundTransactionCommand request, CancellationToken cancellationToken)
    {
        _logger.LogInformation(
            "Processing refund transaction command: TransactionId={TransactionId}, Amount={Amount}, Currency={Currency}, Reason={Reason}",
            request.TransactionId,
            request.Amount,
            request.Currency,
            request.Reason);

        var result = await _paymentService.RefundTransactionAsync(
            request.TransactionId, 
            request.Amount, 
            request.Currency, 
            request.Reason, 
            cancellationToken);

        if (!result.IsSuccess)
        {
            _logger.LogWarning(
                "Refund transaction failed: TransactionId={TransactionId}, Error={Error}",
                request.TransactionId,
                result.Error);
        }

        return result;
    }
}

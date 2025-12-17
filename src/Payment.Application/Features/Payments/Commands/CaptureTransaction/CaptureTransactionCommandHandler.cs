using System.Threading;
using System.Threading.Tasks;
using MediatR;
using Microsoft.Extensions.Logging;
using Payment.Application.Interfaces;
using Payment.Contract.Common;
using Payment.Contract.V1.Payments;

namespace Payment.Application.Features.Payments.Commands.CaptureTransaction;

public class CaptureTransactionCommandHandler : IRequestHandler<CaptureTransactionCommand, Result<CaptureTransactionResponse>>
{
    private readonly IPaymentService _paymentService;
    private readonly ILogger<CaptureTransactionCommandHandler> _logger;

    public CaptureTransactionCommandHandler(
        IPaymentService paymentService,
        ILogger<CaptureTransactionCommandHandler> logger)
    {
        _paymentService = paymentService;
        _logger = logger;
    }

    public async Task<Result<CaptureTransactionResponse>> Handle(CaptureTransactionCommand request, CancellationToken cancellationToken)
    {
        _logger.LogInformation(
            "Processing capture transaction command: TransactionId={TransactionId}, Amount={Amount}, Currency={Currency}, Reason={Reason}",
            request.TransactionId,
            request.Amount,
            request.Currency,
            request.Reason);

        var result = await _paymentService.CaptureTransactionAsync(
            request.TransactionId,
            request.Amount,
            request.Currency,
            request.Reason,
            cancellationToken);

        if (!result.IsSuccess)
        {
            _logger.LogWarning(
                "Capture transaction failed: TransactionId={TransactionId}, Error={Error}",
                request.TransactionId,
                result.Error);
        }

        return result;
    }
}

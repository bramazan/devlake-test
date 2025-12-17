using System.Threading;
using System.Threading.Tasks;
using MediatR;
using Microsoft.Extensions.Logging;
using Payment.Application.Interfaces;
using Payment.Contract.Common;
using Payment.Contract.V1.Payments;

namespace Payment.Application.Features.Payments.Commands.VoidTransaction;

public class VoidTransactionCommandHandler : IRequestHandler<VoidTransactionCommand, Result<VoidTransactionResponse>>
{
    private readonly IPaymentService _paymentService;
    private readonly ILogger<VoidTransactionCommandHandler> _logger;

    public VoidTransactionCommandHandler(
        IPaymentService paymentService,
        ILogger<VoidTransactionCommandHandler> logger)
    {
        _paymentService = paymentService;
        _logger = logger;
    }

    public async Task<Result<VoidTransactionResponse>> Handle(VoidTransactionCommand request, CancellationToken cancellationToken)
    {
        _logger.LogInformation(
            "Processing void transaction command: TransactionId={TransactionId}, Reason={Reason}",
            request.TransactionId,
            request.Reason);

        var result = await _paymentService.VoidTransactionAsync(request.TransactionId, request.Reason, cancellationToken);

        if (!result.IsSuccess)
        {
            _logger.LogWarning(
                "Void transaction failed: TransactionId={TransactionId}, Error={Error}",
                request.TransactionId,
                result.Error);
        }

        return result;
    }
}

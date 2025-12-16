using System.Threading;
using System.Threading.Tasks;
using MediatR;
using Payment.Application.Interfaces;
using Payment.Contract.Common;
using Payment.Contract.V1.Payments;

namespace Payment.Application.Features.Payments.Commands.InitThreeDSecure;

public class InitThreeDSecureCommandHandler : IRequestHandler<InitThreeDSecureCommand, Result<InitThreeDSecureResponse>>
{
    private readonly IPaymentService _paymentService;

    public InitThreeDSecureCommandHandler(IPaymentService paymentService)
    {
        _paymentService = paymentService;
    }

    public async Task<Result<InitThreeDSecureResponse>> Handle(InitThreeDSecureCommand request, CancellationToken cancellationToken)
    {
        return await _paymentService.InitThreeDSecureAsync(request.TransactionId, request.Request, cancellationToken);
    }
}

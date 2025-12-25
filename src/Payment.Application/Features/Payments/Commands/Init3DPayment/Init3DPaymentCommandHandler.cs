using System.Threading;
using System.Threading.Tasks;
using MediatR;
using Payment.Application.Interfaces;
using Payment.Contract.Common;
using Payment.Contract.V1.Payments;

namespace Payment.Application.Features.Payments.Commands.Init3DPayment;

public class Init3DPaymentCommandHandler : IRequestHandler<Init3DPaymentCommand, Result<InitThreeDSecureResponse>>
{
    private readonly IPaymentService _paymentService;

    public Init3DPaymentCommandHandler(IPaymentService paymentService)
    {
        _paymentService = paymentService;
    }

    public async Task<Result<InitThreeDSecureResponse>> Handle(Init3DPaymentCommand command, CancellationToken cancellationToken)
    {
        return await _paymentService.Init3DPaymentAsync(command.Request, cancellationToken);
    }
}

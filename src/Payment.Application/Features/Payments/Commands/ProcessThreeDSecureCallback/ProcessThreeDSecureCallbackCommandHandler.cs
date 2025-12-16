using System.Threading;
using System.Threading.Tasks;
using MediatR;
using Payment.Application.Interfaces;
using Payment.Contract.Common;
using Payment.Contract.V1.Payments;

namespace Payment.Application.Features.Payments.Commands.ProcessThreeDSecureCallback;

public class ProcessThreeDSecureCallbackCommandHandler : IRequestHandler<ProcessThreeDSecureCallbackCommand, Result<ThreeDSecureCallbackResult>>
{
    private readonly IPaymentService _paymentService;

    public ProcessThreeDSecureCallbackCommandHandler(IPaymentService paymentService)
    {
        _paymentService = paymentService;
    }

    public async Task<Result<ThreeDSecureCallbackResult>> Handle(ProcessThreeDSecureCallbackCommand request, CancellationToken cancellationToken)
    {
        return await _paymentService.ProcessThreeDSecureCallbackAsync(
            request.SessionId,
            request.MdStatus,
            request.Cavv,
            request.Eci,
            request.Xid,
            request.Hash,
            cancellationToken);
    }
}

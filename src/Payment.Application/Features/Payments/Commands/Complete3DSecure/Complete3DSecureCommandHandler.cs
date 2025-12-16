using MediatR;
using Payment.Application.Interfaces;
using Payment.Contract.Common;
using Payment.Contract.V1.Payments;

namespace Payment.Application.Features.Payments.Commands.Complete3DSecure;

public class Complete3DSecureCommandHandler : IRequestHandler<Complete3DSecureCommand, Result<Complete3DSecureResponse>>
{
    private readonly IPaymentService _paymentService;

    public Complete3DSecureCommandHandler(IPaymentService paymentService)
    {
        _paymentService = paymentService;
    }

    public async Task<Result<Complete3DSecureResponse>> Handle(Complete3DSecureCommand request, CancellationToken cancellationToken)
    {
        return await _paymentService.Complete3DSecureAsync(request.TransactionId, cancellationToken);
    }
}

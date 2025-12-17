using System;
using System.Threading;
using System.Threading.Tasks;
using MassTransit;
using MediatR;
using Payment.Application.Interfaces;
using Payment.Contract.Common;
using Payment.Contract.Events;
using Payment.Contract.V1.Payments;

namespace Payment.Application.Features.Payments.Commands.Complete3DSecure;

public class Complete3DSecureCommandHandler : IRequestHandler<Complete3DSecureCommand, Result<Complete3DSecureResponse>>
{
    private readonly IPaymentService _paymentService;
    private readonly IPublishEndpoint _publishEndpoint;

    public Complete3DSecureCommandHandler(IPaymentService paymentService, IPublishEndpoint publishEndpoint)
    {
        _paymentService = paymentService;
        _publishEndpoint = publishEndpoint;
    }

    public async Task<Result<Complete3DSecureResponse>> Handle(Complete3DSecureCommand request, CancellationToken cancellationToken)
    {
        var result = await _paymentService.Complete3DSecureAsync(request.TransactionId, cancellationToken);

        if (result.IsSuccess)
        {
            await _publishEndpoint.Publish(new ThreeDCompletedEvent(
                request.TransactionId,
                true,
                DateTime.UtcNow
            ), cancellationToken);
        }

        return result;
    }
}

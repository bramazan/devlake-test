using System;
using System.Threading;
using System.Threading.Tasks;
using MassTransit;
using MediatR;
using Payment.Application.Interfaces;
using Payment.Contract.Common;
using Payment.Contract.Events;
using Payment.Contract.V1.Payments;

namespace Payment.Application.Features.Payments.Commands.ProcessThreeDSecureCallback;

public class ProcessThreeDSecureCallbackCommandHandler : IRequestHandler<ProcessThreeDSecureCallbackCommand, Result<ThreeDSecureCallbackResult>>
{
    private readonly IPaymentService _paymentService;
    private readonly IPublishEndpoint _publishEndpoint;

    public ProcessThreeDSecureCallbackCommandHandler(IPaymentService paymentService, IPublishEndpoint publishEndpoint)
    {
        _paymentService = paymentService;
        _publishEndpoint = publishEndpoint;
    }

    public async Task<Result<ThreeDSecureCallbackResult>> Handle(ProcessThreeDSecureCallbackCommand request, CancellationToken cancellationToken)
    {
        var result = await _paymentService.ProcessThreeDSecureCallbackAsync(
            request.SessionId,
            request.MdStatus,
            request.Cavv,
            request.Eci,
            request.Xid,
            request.MD, // Pass MD (mapped from request form data)
            request.Hash,
            cancellationToken);

        if (result.IsSuccess && Guid.TryParse(result.Value.TransactionId, out var transactionId))
        {
            await _publishEndpoint.Publish(new ThreeDCallbackReceivedEvent(
                transactionId,
                request.MdStatus ?? string.Empty,
                DateTime.UtcNow
            ), cancellationToken);
        }

        return result;
    }
}

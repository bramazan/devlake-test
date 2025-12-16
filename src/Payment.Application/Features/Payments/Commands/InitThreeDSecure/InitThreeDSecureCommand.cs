using System;
using MediatR;
using Payment.Contract.Common;
using Payment.Contract.V1.Payments;

namespace Payment.Application.Features.Payments.Commands.InitThreeDSecure;

public class InitThreeDSecureCommand : IRequest<Result<InitThreeDSecureResponse>>
{
    public Guid TransactionId { get; }
    public InitThreeDSecureRequest Request { get; }

    public InitThreeDSecureCommand(Guid transactionId, InitThreeDSecureRequest request)
    {
        TransactionId = transactionId;
        Request = request;
    }
}

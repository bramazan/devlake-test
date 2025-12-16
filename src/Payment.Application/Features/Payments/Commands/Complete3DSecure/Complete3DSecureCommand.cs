using MediatR;
using Payment.Contract.Common;
using Payment.Contract.V1.Payments;

namespace Payment.Application.Features.Payments.Commands.Complete3DSecure;

public class Complete3DSecureCommand : IRequest<Result<Complete3DSecureResponse>>
{
    public Guid TransactionId { get; }

    public Complete3DSecureCommand(Guid transactionId)
    {
        TransactionId = transactionId;
    }
}

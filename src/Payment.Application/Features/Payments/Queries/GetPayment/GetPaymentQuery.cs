using System;
using MediatR;
using Payment.Contract.Common;
using Payment.Contract.V1.Payments;

namespace Payment.Application.Features.Payments.Queries.GetPayment;

public class GetPaymentQuery : IRequest<Result<PaymentResponse>>
{
    public Guid TransactionId { get; set; }

    public GetPaymentQuery(Guid transactionId)
    {
        TransactionId = transactionId;
    }
}

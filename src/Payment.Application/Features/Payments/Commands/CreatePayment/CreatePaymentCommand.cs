using MediatR;
using Payment.Contract.Common;
using Payment.Contract.V1.Payments;

namespace Payment.Application.Features.Payments.Commands.CreatePayment;

public class CreatePaymentCommand : IRequest<Result<PaymentResponse>>
{
    public PaymentRequest PaymentRequest { get; set; }

    public CreatePaymentCommand(PaymentRequest paymentRequest)
    {
        PaymentRequest = paymentRequest;
    }
}

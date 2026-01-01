using MediatR;
using Payment.Contract.Common;
using Payment.Contract.V1.Payments;

namespace Payment.Application.Features.Payments.Commands.CreatePayment;

public class CreatePaymentCommand : IRequest<Result<PaymentResponse>>
{
    public PaymentContractRequest PaymentRequest { get; set; }

    public CreatePaymentCommand(PaymentContractRequest paymentRequest)
    {
        PaymentRequest = paymentRequest;
    }
}

using System.Threading;
using System.Threading.Tasks;
using MediatR;
using Payment.Application.Interfaces;
using Payment.Contract.Common;
using Payment.Contract.V1.Payments;

namespace Payment.Application.Features.Payments.Queries.GetPayment;

public class GetPaymentQueryHandler : IRequestHandler<GetPaymentQuery, Result<PaymentResponse>>
{
    private readonly IPaymentService _paymentService;

    public GetPaymentQueryHandler(IPaymentService paymentService)
    {
        _paymentService = paymentService;
    }

    public async Task<Result<PaymentResponse>> Handle(GetPaymentQuery request, CancellationToken cancellationToken)
    {
        return await _paymentService.GetPaymentStatusAsync(request.TransactionId, cancellationToken);
    }
}

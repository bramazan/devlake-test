using System;
using System.Threading;
using System.Threading.Tasks;
using MassTransit;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Payment.Application.Interfaces;
using Payment.Contract.Common;
using Payment.Contract.Events;
using Payment.Contract.V1.Payments;

namespace Payment.Application.Features.Payments.Commands.InitThreeDSecure;

public class InitThreeDSecureCommandHandler : IRequestHandler<InitThreeDSecureCommand, Result<InitThreeDSecureResponse>>
{
    private readonly IPaymentService _paymentService;
    private readonly IAppDbContext _dbContext;
    private readonly IPublishEndpoint _publishEndpoint;

    public InitThreeDSecureCommandHandler(IPaymentService paymentService, IAppDbContext dbContext, IPublishEndpoint publishEndpoint)
    {
        _paymentService = paymentService;
        _dbContext = dbContext;
        _publishEndpoint = publishEndpoint;
    }

    public async Task<Result<InitThreeDSecureResponse>> Handle(InitThreeDSecureCommand request, CancellationToken cancellationToken)
    {
        var result = await _paymentService.InitThreeDSecureAsync(request.TransactionId, request.Request, cancellationToken);

        if (result.IsSuccess)
        {
            var transaction = await _dbContext.Transactions
                .FirstOrDefaultAsync(t => t.Id == request.TransactionId, cancellationToken);

            if (transaction != null)
            {
                await _publishEndpoint.Publish(new ThreeDInitiatedEvent(
                    transaction.Id,
                    transaction.MerchantId,
                    transaction.Amount,
                    transaction.Currency,
                    DateTime.UtcNow
                ), cancellationToken);
            }
        }

        return result;
    }
}

using MediatR;
using Microsoft.EntityFrameworkCore;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Payment.Application.Interfaces;
using Payment.Application.Interfaces;
using Payment.Contract.Common;
using Payment.Domain.Enums;


namespace Payment.Application.Features.PaymentLinks.Commands.CancelPaymentLink;

public record CancelPaymentLinkCommand(Guid PaymentLinkId, Guid MerchantId) : IRequest<Result<bool>>;

public class CancelPaymentLinkCommandHandler : IRequestHandler<CancelPaymentLinkCommand, Result<bool>>
{
    private readonly IAppDbContext _context;

    public CancelPaymentLinkCommandHandler(IAppDbContext context)
    {
        _context = context;
    }

    public async Task<Result<bool>> Handle(CancelPaymentLinkCommand request, CancellationToken cancellationToken)
    {
        var link = await _context.PaymentLinks
            .FirstOrDefaultAsync(x => x.Id == request.PaymentLinkId && x.MerchantId == request.MerchantId, cancellationToken);

        if (link == null)
        {
            return Result<bool>.NotFound("Payment link not found or access denied");
        }

        if (link.Status == PaymentLinkStatus.Paid)
        {
             return Result<bool>.Failure("Paid links cannot be cancelled", "PaymentLink.AlreadyPaid", ErrorCategories.Validation);
        }
        
        if (link.Status == PaymentLinkStatus.Cancelled)
        {
             return Result<bool>.Success(true); // Already cancelled
        }

        link.Status = PaymentLinkStatus.Cancelled;
        await _context.SaveChangesAsync(cancellationToken);

        return Result<bool>.Success(true);
    }
}

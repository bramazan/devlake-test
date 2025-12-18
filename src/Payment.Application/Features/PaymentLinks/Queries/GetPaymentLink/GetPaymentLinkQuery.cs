using MediatR;
using Microsoft.EntityFrameworkCore;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Payment.Application.Features.PaymentLinks.Commands.CreatePaymentLink; // For DTO
using Payment.Application.Interfaces;
using Payment.Contract.Common;

namespace Payment.Application.Features.PaymentLinks.Queries.GetPaymentLink;

public record GetPaymentLinkQuery(string LinkToken) : IRequest<Result<CreatePaymentLinkDto>>;

public class GetPaymentLinkQueryHandler : IRequestHandler<GetPaymentLinkQuery, Result<CreatePaymentLinkDto>>
{
    private readonly IAppDbContext _context;

    public GetPaymentLinkQueryHandler(IAppDbContext context)
    {
        _context = context;
    }

    public async Task<Result<CreatePaymentLinkDto>> Handle(GetPaymentLinkQuery request, CancellationToken cancellationToken)
    {
        var link = await _context.PaymentLinks
            .FirstOrDefaultAsync(x => x.LinkToken == request.LinkToken, cancellationToken);

        if (link == null)
        {
            return Result<CreatePaymentLinkDto>.NotFound("Payment link not found");
        }
        
        // Return logic can be enhanced (e.g. check expiry here and return distinct error, or just status)
        
        var paymentUrl = $"https://pay.odeal.com/pay/{link.LinkToken}";

        return Result<CreatePaymentLinkDto>.Success(new CreatePaymentLinkDto(
            link.LinkToken,
            paymentUrl,
            link.ExpiryDate,
            link.Status,
            link.Amount,
            link.Currency,
            link.Description
        ));
    }
}

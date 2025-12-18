using MediatR;
using MediatR;
using MediatR;
using Payment.Contract.Common;
using Payment.Application.Interfaces;
using Payment.Domain.Entities;
using Payment.Domain.Enums;


namespace Payment.Application.Features.PaymentLinks.Commands.CreatePaymentLink;

public class CreatePaymentLinkCommandHandler : IRequestHandler<CreatePaymentLinkCommand, Result<CreatePaymentLinkDto>>
{
    private readonly IAppDbContext _context;

    public CreatePaymentLinkCommandHandler(IAppDbContext context)
    {
        _context = context;
    }

    public async Task<Result<CreatePaymentLinkDto>> Handle(CreatePaymentLinkCommand request, CancellationToken cancellationToken)
    {
        // Generate a secure random token (e.g. NanoID or just Guid for now)
        // For simplicity using Guid + specific prefix or NanoID logic if available.
        // Using strict Guid for now to match current simple design.
        var token = Guid.NewGuid().ToString("N"); 

        var paymentLink = new PaymentLink
        {
            MerchantId = request.MerchantId,
            LinkToken = token,
            Amount = request.Amount,
            Currency = request.Currency,
            Description = request.Description,
            ExpiryDate = request.ExpiryDate ?? DateTime.UtcNow.AddDays(7), // Default 7 days
            Status = PaymentLinkStatus.Active,
            InstallmentEnabled = request.InstallmentEnabled,
            ReferenceNumber = request.ReferenceNumber
        };

        _context.PaymentLinks.Add(paymentLink);
        await _context.SaveChangesAsync(cancellationToken);

        var paymentUrl = $"https://pay.odeal.com/pay/{token}"; // This should be configurable

        return Result<CreatePaymentLinkDto>.Success(new CreatePaymentLinkDto(
            paymentLink.LinkToken,
            paymentUrl,
            paymentLink.ExpiryDate,
            paymentLink.Status,
            paymentLink.Amount,
            paymentLink.Currency,
            paymentLink.Description
        ));
    }
}

using FluentValidation;

namespace Payment.Application.Features.PaymentLinks.Commands.CreatePaymentLink;

public class CreatePaymentLinkCommandValidator : AbstractValidator<CreatePaymentLinkCommand>
{
    public CreatePaymentLinkCommandValidator()
    {
        RuleFor(v => v.MerchantId)
            .NotEmpty();

        RuleFor(v => v.Amount)
            .GreaterThan(0);

        RuleFor(v => v.Currency)
            .NotEmpty()
            .Length(3);

        RuleFor(v => v.Description)
            .NotEmpty()
            .MaximumLength(200);
    }
}

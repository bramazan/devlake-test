using FluentValidation;

namespace Payment.Application.Features.Payments.Commands.CreatePayment;

public class CreatePaymentCommandValidator : AbstractValidator<CreatePaymentCommand>
{
    public CreatePaymentCommandValidator()
    {
        RuleFor(x => x.PaymentRequest.TransactionId).NotEmpty();
        RuleFor(x => x.PaymentRequest.MerchantId).NotEmpty();
        RuleFor(x => x.PaymentRequest.Amount).NotNull();
        RuleFor(x => x.PaymentRequest.Amount.Amount).GreaterThan(0);
        RuleFor(x => x.PaymentRequest.Amount.Currency).NotEmpty().Length(3);
        RuleFor(x => x.PaymentRequest.Card).NotNull();
        RuleFor(x => x.PaymentRequest.Card.Number).CreditCard();
        RuleFor(x => x.PaymentRequest.Card.Cvv).NotEmpty().Length(3, 4);
        RuleFor(x => x.PaymentRequest.Installment).InclusiveBetween(1, 12);
    }
}

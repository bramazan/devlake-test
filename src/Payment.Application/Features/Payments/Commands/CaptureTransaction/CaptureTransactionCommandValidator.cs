using FluentValidation;

namespace Payment.Application.Features.Payments.Commands.CaptureTransaction;

public class CaptureTransactionCommandValidator : AbstractValidator<CaptureTransactionCommand>
{
    public CaptureTransactionCommandValidator()
    {
        RuleFor(x => x.TransactionId)
            .NotEmpty().WithMessage("TransactionId is required.");

        When(x => x.Amount.HasValue, () =>
        {
            RuleFor(x => x.Amount!.Value)
                .GreaterThan(0).WithMessage("Amount must be greater than zero.");
        });

        When(x => !string.IsNullOrEmpty(x.Currency), () =>
        {
            RuleFor(x => x.Currency!)
                .Length(3).WithMessage("Currency must be a 3-letter ISO code.");
        });

        RuleFor(x => x.Reason)
            .MaximumLength(500).WithMessage("Reason must not exceed 500 characters.");
    }
}

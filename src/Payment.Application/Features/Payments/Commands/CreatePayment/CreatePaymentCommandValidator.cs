using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Payment.Application.Interfaces;

namespace Payment.Application.Features.Payments.Commands.CreatePayment;

public class CreatePaymentCommandValidator : AbstractValidator<CreatePaymentCommand>
{
    private readonly IAppDbContext _dbContext;

    public CreatePaymentCommandValidator(IAppDbContext dbContext)
    {
        _dbContext = dbContext;

        // Basic fields
        RuleFor(x => x.PaymentRequest.MerchantId)
            .NotEmpty()
            .WithMessage("MerchantId is required");

        RuleFor(x => x.PaymentRequest.Amount)
            .NotNull()
            .WithMessage("Amount is required");

        RuleFor(x => x.PaymentRequest.Amount.Amount)
            .GreaterThan(0)
            .WithMessage("Amount must be greater than 0");

        RuleFor(x => x.PaymentRequest.Amount.Currency)
            .NotEmpty()
            .Length(3)
            .WithMessage("Currency must be 3 characters (e.g., TRY, USD, EUR)");

        // Card validation
        RuleFor(x => x.PaymentRequest.Card)
            .NotNull()
            .WithMessage("Card information is required");

        When(x => x.PaymentRequest.Card != null, () =>
        {
            RuleFor(x => x.PaymentRequest.Card.Number)
                .NotEmpty()
                .CreditCard()
                .WithMessage("Invalid card number");

            RuleFor(x => x.PaymentRequest.Card.Cvv)
                .NotEmpty()
                .Length(3, 4)
                .WithMessage("CVV must be 3 or 4 digits");

            RuleFor(x => x.PaymentRequest.Card.HolderName)
                .NotEmpty()
                .WithMessage("Card holder name is required");

            RuleFor(x => x.PaymentRequest.Card.ExpireMonth)
                .NotEmpty()
                .Matches(@"^(0[1-9]|1[0-2])$")
                .WithMessage("Expire month must be between 01-12");

            RuleFor(x => x.PaymentRequest.Card.ExpireYear)
                .NotEmpty()
                .Matches(@"^\d{2}$")
                .WithMessage("Expire year must be 2 digits (e.g., 25 for 2025)");
        });

        RuleFor(x => x.PaymentRequest.Installment)
            .InclusiveBetween(1, 12)
            .WithMessage("Installment must be between 1 and 12");

        // Billing Address validation
        When(x => x.PaymentRequest.BillingAddress != null, () =>
        {
            RuleFor(x => x.PaymentRequest.BillingAddress!.City)
                .NotEmpty()
                .WithMessage("Billing address city is required")
                .MustAsync(async (cityCode, cancellation) =>
                {
                    if (string.IsNullOrEmpty(cityCode))
                        return false;

                    // Check if city exists in database
                    var cityExists = await _dbContext.Cities
                        .AnyAsync(c => c.Code == cityCode && c.IsActive, cancellation);

                    return cityExists;
                })
                .WithMessage("Invalid city code. Please use a valid Turkish city code (e.g., '34' for Istanbul, '06' for Ankara)");

            RuleFor(x => x.PaymentRequest.BillingAddress!.Address)
                .NotEmpty()
                .WithMessage("Billing address is required");
        });

        // Shipping Address validation
        When(x => x.PaymentRequest.ShippingAddress != null, () =>
        {
            RuleFor(x => x.PaymentRequest.ShippingAddress!.City)
                .NotEmpty()
                .WithMessage("Shipping address city is required")
                .MustAsync(async (cityCode, cancellation) =>
                {
                    if (string.IsNullOrEmpty(cityCode))
                        return false;

                    // Check if city exists in database
                    var cityExists = await _dbContext.Cities
                        .AnyAsync(c => c.Code == cityCode && c.IsActive, cancellation);

                    return cityExists;
                })
                .WithMessage("Invalid city code. Please use a valid Turkish city code (e.g., '34' for Istanbul, '06' for Ankara)");

            RuleFor(x => x.PaymentRequest.ShippingAddress!.Address)
                .NotEmpty()
                .WithMessage("Shipping address is required");
        });

        // Buyer validation (optional but validate if provided)
        When(x => x.PaymentRequest.Buyer != null, () =>
        {
            RuleFor(x => x.PaymentRequest.Buyer!.Email)
                .EmailAddress()
                .When(x => !string.IsNullOrEmpty(x.PaymentRequest.Buyer?.Email))
                .WithMessage("Invalid email address");

            RuleFor(x => x.PaymentRequest.Buyer!.Phone)
                .Matches(@"^\+?[\d\s\-\(\)]+$")
                .When(x => !string.IsNullOrEmpty(x.PaymentRequest.Buyer?.Phone))
                .WithMessage("Invalid phone number");
        });

        // Basket Items validation
        When(x => x.PaymentRequest.BasketItems != null && x.PaymentRequest.BasketItems.Count > 0, () =>
        {
            RuleForEach(x => x.PaymentRequest.BasketItems)
                .ChildRules(item =>
                {
                    item.RuleFor(i => i.Name)
                        .NotEmpty()
                        .WithMessage("Basket item name is required");

                    item.RuleFor(i => i.Price)
                        .GreaterThan(0)
                        .WithMessage("Basket item price must be greater than 0");

                    item.RuleFor(i => i.Quantity)
                        .GreaterThan(0)
                        .WithMessage("Basket item quantity must be greater than 0");
                });
        });
    }
}

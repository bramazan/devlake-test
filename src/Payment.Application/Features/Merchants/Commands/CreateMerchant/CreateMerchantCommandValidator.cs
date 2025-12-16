using FluentValidation;

namespace Payment.Application.Features.Merchants.Commands.CreateMerchant;

public class CreateMerchantCommandValidator : AbstractValidator<CreateMerchantCommand>
{
    public CreateMerchantCommandValidator()
    {
        RuleFor(x => x.Request.Name)
            .NotEmpty().WithMessage("Name is required")
            .MaximumLength(250);

        RuleFor(x => x.Request.TaxId)
            .NotEmpty()
            .Must(IsValidTaxId).WithMessage("Invalid Tax ID (TCKN/VKN check failed)");

        RuleFor(x => x.Request.Mcc)
            .NotEmpty()
            .Length(4).WithMessage("MCC must be 4 characters")
            .Matches("^[0-9]+$").WithMessage("MCC must be numeric");

        RuleFor(x => x.Request.Email)
            .NotEmpty()
            .EmailAddress()
            .MaximumLength(100);

        RuleFor(x => x.Request.ContactPhone)
            .MaximumLength(20);

        RuleFor(x => x.Request.City)
            .NotEmpty()
            .MaximumLength(50);
            
        RuleFor(x => x.Request.Address)
            .MaximumLength(500);
    }

    private bool IsValidTaxId(string taxId)
    {
        if (string.IsNullOrWhiteSpace(taxId)) return false;
        
        // Basic length check for now. Algorithmic check (Mod10/checksum) is TODO for production.
        return taxId.Length == 10 || taxId.Length == 11;
    }
}
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Payment.Application.Features.PaymentLinks.Queries.GetPaymentLink;
using Payment.Application.Features.PaymentLinks.Commands.CreatePaymentLink;
using Payment.Domain.Enums;

namespace Payment.Api.Pages;

public class PayModel : PageModel
{
    private readonly IMediator _mediator;

    public PayModel(IMediator mediator)
    {
        _mediator = mediator;
    }

    public CreatePaymentLinkDto? Link { get; private set; }

    public async Task<IActionResult> OnGetAsync(string token)
    {
        if (string.IsNullOrEmpty(token))
        {
            return RedirectToPage("Error", new { message = "Token is required" });
        }

        var result = await _mediator.Send(new GetPaymentLinkQuery(token));

        if (!result.IsSuccess)
        {
            return RedirectToPage("Error", new { message = result.Error });
        }

        if (result.Value.ExpiryDate < DateTime.UtcNow)
        {
            return RedirectToPage("Error", new { message = "This payment link has expired." });
        }

        if (result.Value.Status != PaymentLinkStatus.Active)
        {
             return RedirectToPage("Error", new { message = "This payment link is no longer active." });
        }

        Link = result.Value;
        return Page();
    }
}

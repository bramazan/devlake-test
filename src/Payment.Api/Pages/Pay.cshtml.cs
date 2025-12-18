using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Payment.Application.Features.PaymentLinks.Commands.CreatePaymentLink; // For DTO
using Payment.Application.Features.PaymentLinks.Queries.GetPaymentLink;

namespace Payment.Api.Pages;

public class PayModel : PageModel
{
    private readonly ISender _sender;

    public PayModel(ISender sender)
    {
        _sender = sender;
    }

    public CreatePaymentLinkDto Link { get; private set; }
    public string MerchantName { get; set; } = "Ödeal Üye İşyeri";

    public async Task<IActionResult> OnGetAsync(string token)
    {
        if (string.IsNullOrEmpty(token))
        {
            return RedirectToPage("Error", new { msg = "Link bulunamadı." });
        }

        var result = await _sender.Send(new GetPaymentLinkQuery(token));

        if (!result.IsSuccess)
        {
            return RedirectToPage("Error", new { msg = "Link geçerli değil veya süresi dolmuş." });
        }
        
        Link = result.Value;
        
        // Check expiry manually if not checked in Query
        if (Link.ExpiryDate.HasValue && Link.ExpiryDate < DateTime.UtcNow)
        {
             return RedirectToPage("Error", new { msg = "Linkin süresi dolmuş." });
        }
        
        if (Link.Status != Domain.Enums.PaymentLinkStatus.Active)
        {
             return RedirectToPage("Error", new { msg = "Bu link ile daha önce ödeme yapılmış veya iptal edilmiş." });
        }

        return Page();
    }
}

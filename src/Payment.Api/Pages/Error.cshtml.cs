using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Payment.Api.Pages;

public class ErrorModel : PageModel
{
    [BindProperty(SupportsGet = true)]
    public string? ErrorMessage { get; set; }

    public void OnGet(string? message)
    {
        ErrorMessage = message ?? "An unexpected error occurred.";
    }
}

using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Payment.Api.Pages;

public class ErrorModel : PageModel
{
    public void OnGet(string? msg)
    {
        ViewData["Message"] = msg;
    }
}

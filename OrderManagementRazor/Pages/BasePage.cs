using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace OrderManagementRazor.Pages;

public class BasePage : PageModel
{
    public IActionResult RequireLogin()
    {
        if (HttpContext.Session.GetString("UserName") == null)
            return RedirectToPage("/Account/Login");
        return null!;
    }
}

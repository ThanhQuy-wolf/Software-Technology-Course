using Microsoft.AspNetCore.Mvc.RazorPages;

namespace OrderManagementRazor.Pages;

public class IndexModel : PageModel
{
    public void OnGet()
    {
        if (HttpContext.Session.GetString("UserName") == null)
            Response.Redirect("/Account/Login");
    }
}

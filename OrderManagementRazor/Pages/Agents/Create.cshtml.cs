using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using OrderManagementRazor.Models;

namespace OrderManagementRazor.Pages.Agents;

public class CreateModel : PageModel
{
    private readonly OrderDbContext _context;
    public CreateModel(OrderDbContext context) => _context = context;

    [BindProperty]
    public Agent Agent { get; set; } = new Agent();

    public IActionResult OnGet()
    {
        if (HttpContext.Session.GetString("UserName") == null)
            return RedirectToPage("/Account/Login");
        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (HttpContext.Session.GetString("UserName") == null)
            return RedirectToPage("/Account/Login");
        if (!ModelState.IsValid) return Page();
        _context.Agents.Add(Agent);
        await _context.SaveChangesAsync();
        return RedirectToPage("Index");
    }
}

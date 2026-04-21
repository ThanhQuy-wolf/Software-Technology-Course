using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using OrderManagementRazor.Models;

namespace OrderManagementRazor.Pages.Items;

public class CreateModel : PageModel
{
    private readonly OrderDbContext _context;
    public CreateModel(OrderDbContext context) => _context = context;

    [BindProperty]
    public Item Item { get; set; } = new Item();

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
        _context.Items.Add(Item);
        await _context.SaveChangesAsync();
        return RedirectToPage("Index");
    }
}

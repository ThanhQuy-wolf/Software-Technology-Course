using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using OrderManagementRazor.Models;

namespace OrderManagementRazor.Pages.Items;

public class DetailsModel : PageModel
{
    private readonly OrderDbContext _context;
    public DetailsModel(OrderDbContext context) => _context = context;

    public Item Item { get; set; } = null!;

    public async Task<IActionResult> OnGetAsync(int id)
    {
        if (HttpContext.Session.GetString("UserName") == null)
            return RedirectToPage("/Account/Login");
        var item = await _context.Items.FindAsync(id);
        if (item == null) return NotFound();
        Item = item;
        return Page();
    }
}

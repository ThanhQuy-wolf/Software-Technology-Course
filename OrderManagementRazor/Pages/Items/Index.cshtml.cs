using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using OrderManagementRazor.Models;

namespace OrderManagementRazor.Pages.Items;

public class IndexModel : PageModel
{
    private readonly OrderDbContext _context;
    public IndexModel(OrderDbContext context) => _context = context;

    public IList<Item> Items { get; set; } = new List<Item>();

    public async Task<IActionResult> OnGetAsync()
    {
        if (HttpContext.Session.GetString("UserName") == null)
            return RedirectToPage("/Account/Login");
        Items = await _context.Items.OrderBy(i => i.ItemName).ToListAsync();
        return Page();
    }
}

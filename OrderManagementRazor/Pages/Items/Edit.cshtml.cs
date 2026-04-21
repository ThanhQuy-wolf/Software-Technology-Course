using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using OrderManagementRazor.Models;

namespace OrderManagementRazor.Pages.Items;

public class EditModel : PageModel
{
    private readonly OrderDbContext _context;
    public EditModel(OrderDbContext context) => _context = context;

    [BindProperty]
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

    public async Task<IActionResult> OnPostAsync()
    {
        if (HttpContext.Session.GetString("UserName") == null)
            return RedirectToPage("/Account/Login");
        if (!ModelState.IsValid) return Page();
        _context.Attach(Item).State = Microsoft.EntityFrameworkCore.EntityState.Modified;
        await _context.SaveChangesAsync();
        return RedirectToPage("Index");
    }
}

using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using OrderManagementRazor.Models;

namespace OrderManagementRazor.Pages.Agents;

public class EditModel : PageModel
{
    private readonly OrderDbContext _context;
    public EditModel(OrderDbContext context) => _context = context;

    [BindProperty]
    public Agent Agent { get; set; } = null!;

    public async Task<IActionResult> OnGetAsync(int id)
    {
        if (HttpContext.Session.GetString("UserName") == null)
            return RedirectToPage("/Account/Login");
        var agent = await _context.Agents.FindAsync(id);
        if (agent == null) return NotFound();
        Agent = agent;
        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (HttpContext.Session.GetString("UserName") == null)
            return RedirectToPage("/Account/Login");
        if (!ModelState.IsValid) return Page();
        _context.Attach(Agent).State = Microsoft.EntityFrameworkCore.EntityState.Modified;
        await _context.SaveChangesAsync();
        return RedirectToPage("Index");
    }
}

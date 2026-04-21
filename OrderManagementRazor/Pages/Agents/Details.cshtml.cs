using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using OrderManagementRazor.Models;

namespace OrderManagementRazor.Pages.Agents;

public class DetailsModel : PageModel
{
    private readonly OrderDbContext _context;
    public DetailsModel(OrderDbContext context) => _context = context;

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
}

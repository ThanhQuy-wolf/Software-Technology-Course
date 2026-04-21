using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using OrderManagementRazor.Models;

namespace OrderManagementRazor.Pages.Agents;

public class IndexModel : PageModel
{
    private readonly OrderDbContext _context;
    public IndexModel(OrderDbContext context) => _context = context;

    public IList<Agent> Agents { get; set; } = new List<Agent>();

    public async Task<IActionResult> OnGetAsync()
    {
        if (HttpContext.Session.GetString("UserName") == null)
            return RedirectToPage("/Account/Login");
        Agents = await _context.Agents.OrderBy(a => a.AgentName).ToListAsync();
        return Page();
    }
}

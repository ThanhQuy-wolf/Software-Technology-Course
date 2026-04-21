using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using OrderManagementRazor.Models;

namespace OrderManagementRazor.Pages.Agents;

public class DeleteModel : PageModel
{
    private readonly OrderDbContext _context;
    public DeleteModel(OrderDbContext context) => _context = context;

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
        var agent = await _context.Agents.FindAsync(Agent.AgentId);
        if (agent != null)
        {
            _context.Agents.Remove(agent);
            await _context.SaveChangesAsync();
        }
        return RedirectToPage("Index");
    }
}

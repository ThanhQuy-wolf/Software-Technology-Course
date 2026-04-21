using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using OrderManagementRazor.Models;

namespace OrderManagementRazor.Pages.Orders;

public class DetailsModel : PageModel
{
    private readonly OrderDbContext _context;
    public DetailsModel(OrderDbContext context) => _context = context;

    public Order Order { get; set; } = null!;

    public async Task<IActionResult> OnGetAsync(int id)
    {
        if (HttpContext.Session.GetString("UserName") == null)
            return RedirectToPage("/Account/Login");

        var order = await _context.Orders
            .Include(o => o.Agent)
            .Include(o => o.OrderDetails)
                .ThenInclude(d => d.Item)
            .FirstOrDefaultAsync(o => o.OrderId == id);

        if (order == null) return NotFound();
        Order = order;
        return Page();
    }
}

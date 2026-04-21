using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using OrderManagementRazor.Models;

namespace OrderManagementRazor.Pages.Orders;

public class CreateModel : PageModel
{
    private readonly OrderDbContext _context;
    public CreateModel(OrderDbContext context) => _context = context;

    public IList<Agent> Agents { get; set; } = new List<Agent>();
    public IList<Item> Items { get; set; } = new List<Item>();
    public string ErrorMessage { get; set; } = string.Empty;

    public class OrderDetailInput
    {
        public int ItemId { get; set; }
        public int Quantity { get; set; }
        public decimal UnitAmount { get; set; }
    }

    public async Task<IActionResult> OnGetAsync()
    {
        if (HttpContext.Session.GetString("UserName") == null)
            return RedirectToPage("/Account/Login");
        await LoadDropdowns();
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(
        string OrderDate,
        int AgentId,
        List<OrderDetailInput> Items)
    {
        if (HttpContext.Session.GetString("UserName") == null)
            return RedirectToPage("/Account/Login");

        await LoadDropdowns();

        if (string.IsNullOrEmpty(OrderDate) || AgentId <= 0)
        {
            ErrorMessage = "Please fill in all required fields.";
            return Page();
        }

        if (Items == null || !Items.Any(i => i.ItemId > 0))
        {
            ErrorMessage = "Please add at least one item to the order.";
            return Page();
        }

        var order = new Order
        {
            OrderDate = DateOnly.Parse(OrderDate),
            AgentId = AgentId
        };

        using var transaction = await _context.Database.BeginTransactionAsync();
        try
        {
            _context.Orders.Add(order);
            await _context.SaveChangesAsync();

            foreach (var item in Items.Where(i => i.ItemId > 0 && i.Quantity > 0))
            {
                _context.OrderDetails.Add(new OrderDetail
                {
                    OrderId = order.OrderId,
                    ItemId = item.ItemId,
                    Quantity = item.Quantity,
                    UnitAmount = item.UnitAmount
                });
            }
            await _context.SaveChangesAsync();
            await transaction.CommitAsync();
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync();
            ErrorMessage = $"Error saving order: {ex.Message}";
            return Page();
        }

        return RedirectToPage("Index");
    }

    private async Task LoadDropdowns()
    {
        Agents = await _context.Agents.OrderBy(a => a.AgentName).ToListAsync();
        Items = await _context.Items.OrderBy(i => i.ItemName).ToListAsync();
    }
}

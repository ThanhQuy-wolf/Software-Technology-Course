using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using OrderManagementRazor.Models;

namespace OrderManagementRazor.Pages.Reports;

public class IndexModel : PageModel
{
    private readonly OrderDbContext _context;
    public IndexModel(OrderDbContext context) => _context = context;

    // Dropdowns
    public IList<Agent> Agents { get; set; } = new List<Agent>();
    public IList<Item> Items { get; set; } = new List<Item>();

    // Section A — Best-Selling Items
    public class BestItemRow
    {
        public string ItemName { get; set; } = "";
        public string? Size { get; set; }
        public int TotalQty { get; set; }
        public decimal TotalRevenue { get; set; }
    }
    public IList<BestItemRow> BestItems { get; set; } = new List<BestItemRow>();

    // Section B — Items by Agent
    public int SelectedAgentId { get; set; }
    public string SelectedAgentName { get; set; } = "";
    public class AgentItemRow
    {
        public int OrderId { get; set; }
        public string OrderDate { get; set; } = "";
        public string ItemName { get; set; } = "";
        public string? Size { get; set; }
        public int Quantity { get; set; }
        public decimal Amount { get; set; }
    }
    public IList<AgentItemRow> ItemsByAgent { get; set; } = new List<AgentItemRow>();

    // Section C — Agents by Item
    public int SelectedItemId { get; set; }
    public string SelectedItemName { get; set; } = "";
    public class ItemAgentRow
    {
        public string AgentName { get; set; } = "";
        public string? Address { get; set; }
        public int TotalQty { get; set; }
        public decimal TotalSpent { get; set; }
    }
    public IList<ItemAgentRow> AgentsByItem { get; set; } = new List<ItemAgentRow>();

    private async Task LoadDropdowns()
    {
        Agents = await _context.Agents.OrderBy(a => a.AgentName).ToListAsync();
        Items = await _context.Items.OrderBy(i => i.ItemName).ToListAsync();
    }

    public async Task<IActionResult> OnGetAsync()
    {
        if (HttpContext.Session.GetString("UserName") == null)
            return RedirectToPage("/Account/Login");
        await LoadDropdowns();
        return Page();
    }

    // Handler A: Best-Selling Items
    public async Task<IActionResult> OnPostBestItemsAsync()
    {
        if (HttpContext.Session.GetString("UserName") == null)
            return RedirectToPage("/Account/Login");
        await LoadDropdowns();

        BestItems = await _context.OrderDetails
            .Include(d => d.Item)
            .GroupBy(d => new { d.ItemId, d.Item!.ItemName, d.Item.Size })
            .Select(g => new BestItemRow
            {
                ItemName = g.Key.ItemName,
                Size = g.Key.Size,
                TotalQty = g.Sum(d => d.Quantity),
                TotalRevenue = g.Sum(d => d.Quantity * d.UnitAmount)
            })
            .OrderByDescending(r => r.TotalQty)
            .Take(10)
            .ToListAsync();

        return Page();
    }

    // Handler B: Items purchased by a specific Agent
    public async Task<IActionResult> OnPostItemsByAgentAsync(int SelectedAgentId)
    {
        if (HttpContext.Session.GetString("UserName") == null)
            return RedirectToPage("/Account/Login");
        await LoadDropdowns();
        this.SelectedAgentId = SelectedAgentId;

        if (SelectedAgentId > 0)
        {
            var agent = await _context.Agents.FindAsync(SelectedAgentId);
            SelectedAgentName = agent?.AgentName ?? "";

            ItemsByAgent = await _context.OrderDetails
                .Include(d => d.Order).ThenInclude(o => o!.Agent)
                .Include(d => d.Item)
                .Where(d => d.Order!.AgentId == SelectedAgentId)
                .Select(d => new AgentItemRow
                {
                    OrderId = d.OrderId,
                    OrderDate = d.Order!.OrderDate.ToString("dd/MM/yyyy"),
                    ItemName = d.Item!.ItemName,
                    Size = d.Item.Size,
                    Quantity = d.Quantity,
                    Amount = d.Quantity * d.UnitAmount
                })
                .OrderByDescending(r => r.OrderId)
                .ToListAsync();
        }

        return Page();
    }

    // Handler C: Agents who purchased a specific Item
    public async Task<IActionResult> OnPostAgentsByItemAsync(int SelectedItemId)
    {
        if (HttpContext.Session.GetString("UserName") == null)
            return RedirectToPage("/Account/Login");
        await LoadDropdowns();
        this.SelectedItemId = SelectedItemId;

        if (SelectedItemId > 0)
        {
            var item = await _context.Items.FindAsync(SelectedItemId);
            SelectedItemName = item != null ? $"{item.ItemName} ({item.Size})" : "";

            AgentsByItem = await _context.OrderDetails
                .Include(d => d.Order).ThenInclude(o => o!.Agent)
                .Where(d => d.ItemId == SelectedItemId)
                .GroupBy(d => new { d.Order!.Agent!.AgentId, d.Order.Agent.AgentName, d.Order.Agent.Address })
                .Select(g => new ItemAgentRow
                {
                    AgentName = g.Key.AgentName,
                    Address = g.Key.Address,
                    TotalQty = g.Sum(d => d.Quantity),
                    TotalSpent = g.Sum(d => d.Quantity * d.UnitAmount)
                })
                .OrderByDescending(r => r.TotalQty)
                .ToListAsync();
        }

        return Page();
    }
}

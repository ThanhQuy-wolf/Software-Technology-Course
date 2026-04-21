using System.ComponentModel.DataAnnotations;

namespace OrderManagementRazor.Models;

public partial class Order
{
    public int OrderId { get; set; }

    [Required]
    [DataType(DataType.Date)]
    [Display(Name = "Order Date")]
    public DateOnly OrderDate { get; set; }

    [Required]
    [Display(Name = "Agent")]
    public int AgentId { get; set; }

    public virtual Agent? Agent { get; set; }

    public virtual ICollection<OrderDetail> OrderDetails { get; set; } = new List<OrderDetail>();
}

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OrderManagementRazor.Models;

public partial class Item
{
    public int ItemId { get; set; }

    [Required]
    [StringLength(100)]
    [Display(Name = "Item Name")]
    public string ItemName { get; set; } = null!;

    [StringLength(50)]
    public string? Size { get; set; }

    [Required]
    [Column(TypeName = "decimal(18,2)")]
    [DisplayFormat(DataFormatString = "{0:N0}")]
    public decimal Price { get; set; }

    public virtual ICollection<OrderDetail> OrderDetails { get; set; } = new List<OrderDetail>();
}

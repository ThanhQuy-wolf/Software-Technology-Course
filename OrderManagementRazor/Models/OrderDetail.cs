using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OrderManagementRazor.Models;

public partial class OrderDetail
{
    public int Id { get; set; }

    [Required]
    public int OrderId { get; set; }

    [Required]
    [Display(Name = "Item")]
    public int ItemId { get; set; }

    [Required]
    [Range(1, int.MaxValue, ErrorMessage = "Quantity must be at least 1")]
    public int Quantity { get; set; }

    [Required]
    [Column(TypeName = "decimal(18,2)")]
    [Display(Name = "Unit Amount")]
    public decimal UnitAmount { get; set; }

    public virtual Order? Order { get; set; }
    public virtual Item? Item { get; set; }
}

using System.ComponentModel.DataAnnotations;

namespace OrderManagementRazor.Models;

public partial class Agent
{
    public int AgentId { get; set; }

    [Required]
    [StringLength(100)]
    [Display(Name = "Agent Name")]
    public string AgentName { get; set; } = null!;

    [StringLength(200)]
    public string? Address { get; set; }

    public virtual ICollection<Order> Orders { get; set; } = new List<Order>();
}

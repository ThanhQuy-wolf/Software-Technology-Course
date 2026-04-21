using System.ComponentModel.DataAnnotations;

namespace OrderManagementRazor.Models;

public partial class User
{
    public int UserId { get; set; }

    [Required]
    [StringLength(50)]
    public string UserName { get; set; } = null!;

    [StringLength(100)]
    public string? Email { get; set; }

    [Required]
    [StringLength(100)]
    public string Password { get; set; } = null!;

    public bool IsLocked { get; set; }
}

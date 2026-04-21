using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using OrderManagementRazor.Models;
using System.ComponentModel.DataAnnotations;

namespace OrderManagementRazor.Pages.Account;

public class LoginModel : PageModel
{
    private readonly OrderDbContext _context;

    public LoginModel(OrderDbContext context)
    {
        _context = context;
    }

    [BindProperty]
    [Required(ErrorMessage = "Username is required")]
    [Display(Name = "Username")]
    public string UserName { get; set; } = string.Empty;

    [BindProperty]
    [Required(ErrorMessage = "Password is required")]
    [DataType(DataType.Password)]
    [Display(Name = "Password")]
    public string Password { get; set; } = string.Empty;

    public string ErrorMessage { get; set; } = string.Empty;

    public IActionResult OnGet()
    {
        if (HttpContext.Session.GetString("UserName") != null)
            return RedirectToPage("/Index");
        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
            return Page();

        var user = await _context.Users
            .FirstOrDefaultAsync(u => u.UserName == UserName && u.Password == Password);

        if (user == null)
        {
            ErrorMessage = "Invalid username or password.";
            return Page();
        }

        if (user.IsLocked)
        {
            ErrorMessage = "Your account has been locked. Please contact the administrator.";
            return Page();
        }

        HttpContext.Session.SetString("UserName", user.UserName);
        HttpContext.Session.SetInt32("UserID", user.UserId);
        return RedirectToPage("/Index");
    }
}

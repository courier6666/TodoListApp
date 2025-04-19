using System.ComponentModel.DataAnnotations;

namespace TodoListApp.WebApp.Models;

public class ForgotPasswordModel
{
    [Required]
    [EmailAddress]
    public string Email { get; set; } = default!;
}

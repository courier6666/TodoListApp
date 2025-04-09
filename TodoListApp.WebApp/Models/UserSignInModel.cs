using System.ComponentModel.DataAnnotations;

namespace TodoListApp.WebApp.Models;

public class UserSignInModel
{
    [Required]
    public string UserName { get; set; } = default!;

    [DataType(DataType.Password), Required]
    public string Password { get; set; } = default!;
}

using System.ComponentModel.DataAnnotations;

namespace TodoListApp.WebApp.Models
{
    /// <summary>
    /// Represents the model used for user sign-in.
    /// </summary>
    public class UserSignInModel
    {
        /// <summary>
        /// Gets or sets the username for the user.
        /// This property is required.
        /// </summary>
        [Required]
        public string UserName { get; set; } = default!;

        /// <summary>
        /// Gets or sets the password for the user.
        /// This property is required and marked as a password field for secure input.
        /// </summary>
        [DataType(DataType.Password), Required]
        public string Password { get; set; } = default!;
    }
}

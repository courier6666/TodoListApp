using System.ComponentModel.DataAnnotations;

namespace TodoListApp.WebApp.Models
{
    /// <summary>
    /// Represents the model used for the forgot password functionality.
    /// </summary>
    public class ForgotPasswordModel
    {
        /// <summary>
        /// Gets or sets the email address of the user requesting a password reset.
        /// </summary>
        /// <remarks>
        /// The email must be in a valid email format.
        /// </remarks>
        [Required]
        [EmailAddress]
        public string Email { get; set; } = default!;
    }
}

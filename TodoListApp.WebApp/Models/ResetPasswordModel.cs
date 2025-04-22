using System.ComponentModel.DataAnnotations;

namespace TodoListApp.WebApp.Models
{
    /// <summary>
    /// Represents the model used for resetting a user's password.
    /// </summary>
    public class ResetPasswordModel
    {
        /// <summary>
        /// Gets or sets the new password for the user.
        /// This property is required and should be a valid password.
        /// </summary>
        [Required]
        [DataType(DataType.Password)]
        public string Password { get; set; } = default!;

        /// <summary>
        /// Gets or sets the confirmation password to verify the new password.
        /// This property must match the Password property.
        /// </summary>
        [DataType(DataType.Password)]
        [Compare("Password", ErrorMessage = "The password and confirmation password do not match.")]
        public string ConfirmPassword { get; set; } = default!;

        /// <summary>
        /// Gets or sets the email address of the user who is resetting their password.
        /// </summary>
        public string Email { get; set; } = default!;

        /// <summary>
        /// Gets or sets the token used for verifying the password reset request.
        /// </summary>
        public string Token { get; set; } = default!;
    }
}

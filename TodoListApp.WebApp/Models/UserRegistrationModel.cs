using System.ComponentModel.DataAnnotations;

namespace TodoListApp.WebApp.Models
{
    /// <summary>
    /// Represents the model used for user registration.
    /// </summary>
    public class UserRegistrationModel
    {
        /// <summary>
        /// Gets or sets the first name of the user.
        /// This property is required and must have a length between 1 and 100 characters.
        /// </summary>
        [Required]
        [StringLength(100, ErrorMessage = "The {0} must be at least {2} and at max {1} characters long.", MinimumLength = 1)]
        [Display(Name = "First name")]
        public string FirstName { get; set; } = default!;

        /// <summary>
        /// Gets or sets the last name of the user.
        /// This property is required and must have a length between 1 and 100 characters.
        /// </summary>
        [Required]
        [StringLength(100, ErrorMessage = "The {0} must be at least {2} and at max {1} characters long.", MinimumLength = 1)]
        [Display(Name = "Last name")]
        public string LastName { get; set; } = default!;

        /// <summary>
        /// Gets or sets the email address of the user.
        /// This property is required and must be a valid email address.
        /// </summary>
        [Required]
        [EmailAddress]
        [Display(Name = "Email")]
        public string Email { get; set; } = default!;

        /// <summary>
        /// Gets or sets the password for the user.
        /// This property is required and must be between 6 and 100 characters long.
        /// </summary>
        [Required]
        [StringLength(100, ErrorMessage = "The {0} must be at least {2} and at max {1} characters long.", MinimumLength = 6)]
        [DataType(DataType.Password)]
        [Display(Name = "Password")]
        public string Password { get; set; } = default!;

        /// <summary>
        /// Gets or sets the confirmation password to verify the password.
        /// This property must match the Password property.
        /// </summary>
        [DataType(DataType.Password)]
        [Display(Name = "Confirm password")]
        [Compare("Password", ErrorMessage = "The password and confirmation password do not match.")]
        public string ConfirmPassword { get; set; } = default!;
    }
}

using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace TodoListApp.WebApp.Identity;

/// <summary>
/// Represents a user in the application, inheriting from <see cref="IdentityUser{long}"/>.
/// </summary>
public class AppUser : IdentityUser<long>
{
    /// <summary>
    /// Gets or sets the first name of the user.
    /// </summary>
    /// <value>
    /// The first name of the user.
    /// </value>
    /// <remarks>
    /// This field is required and has a maximum length of 100 characters.
    /// </remarks>
    [Required]
    [MaxLength(100)]
    public string FirstName { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the last name of the user.
    /// </summary>
    /// <value>
    /// The last name of the user.
    /// </value>
    /// <remarks>
    /// This field is required and has a maximum length of 100 characters.
    /// </remarks>
    [Required]
    [MaxLength(100)]
    public string LastName { get; set; } = string.Empty;

    /// <summary>
    /// Gets the full name of the user by combining the first and last names.
    /// </summary>
    /// <value>
    /// The full name of the user.
    /// </value>
    public string FullName => $"{this.FirstName} {this.LastName}";
}

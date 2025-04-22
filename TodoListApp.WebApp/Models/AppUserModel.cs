namespace TodoListApp.WebApp.Models
{
    /// <summary>
    /// Represents a user in the application with relevant details.
    /// </summary>
    public class AppUserModel
    {
        /// <summary>
        /// Gets or sets the unique identifier for the user.
        /// </summary>
        public long Id { get; set; }

        /// <summary>
        /// Gets or sets the username of the user.
        /// </summary>
        public string UserName { get; set; } = default!;

        /// <summary>
        /// Gets or sets the first name of the user.
        /// </summary>
        public string FirstName { get; set; } = default!;

        /// <summary>
        /// Gets or sets the last name of the user.
        /// </summary>
        public string LastName { get; set; } = default!;

        /// <summary>
        /// Gets the full name of the user by combining first and last names.
        /// </summary>
        public string FullName => this.FirstName + " " + this.LastName;
    }
}

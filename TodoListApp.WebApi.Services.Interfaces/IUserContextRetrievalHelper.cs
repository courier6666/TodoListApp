namespace TodoListApp.WebApi.Services.Interfaces
{
    /// <summary>
    /// Provides the current user's context, such as their ID, authentication status, and admin rights.
    /// </summary>
    public interface IUserContextRetrievalHelper
    {
        /// <summary>
        /// Gets the ID of the currently authenticated user.
        /// </summary>
        long Id { get; }

        /// <summary>
        /// Gets a value indicating whether the user is authenticated.
        /// </summary>
        bool IsAuthenticated { get; }

        /// <summary>
        /// Gets a value indicating whether the user has administrative privileges.
        /// </summary>
        bool IsAdmin { get; }
    }
}

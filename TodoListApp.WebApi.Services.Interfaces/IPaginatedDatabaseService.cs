using TodoListApp.SharedFeatures.Paging;
using TodoListApp.WebApi.Services.Models;

namespace TodoListApp.WebApi.Services.Interfaces
{
    /// <summary>
    /// Interface for paginated operations on a database service that handles entities of type <typeparamref name="TModel"/>.
    /// </summary>
    /// <typeparam name="TModel">The type of the model for which the paginated operations are defined, must inherit from <see cref="ServiceModel"/>.</typeparam>
    public interface IPaginatedDatabaseService<TModel>
        where TModel : ServiceModel
    {
        /// <summary>
        /// Asynchronously retrieves a page of entities with a specified length.
        /// </summary>
        /// <param name="page">The page number (1-based).</param>
        /// <param name="pageLength">The number of entities per page.</param>
        /// <param name="token">A cancellation token to cancel the operation, if necessary.</param>
        /// <returns>A task representing the asynchronous operation, with a <see cref="PagingInfo{TModel}"/> object containing the paged entities.</returns>
        Task<PagingInfo<TModel>> GetAtPageAsync(int page, int pageLength, CancellationToken? token = default!);
    }
}

using TodoListApp.SharedFeatures.Paging;
using TodoListApp.WebApp.Models;

namespace TodoListApp.WebApp.Services.Interfaces
{
    /// <summary>
    /// Defines the methods for retrieving paginated data for models of type <typeparamref name="TModel"/> in a web API.
    /// </summary>
    /// <typeparam name="TModel">The type of the model, which must inherit from <see cref="ServiceModel"/>.</typeparam>
    public interface IPaginatedWebApiService<TModel>
        where TModel : ServiceModel
    {
        /// <summary>
        /// Asynchronously retrieves a page of models.
        /// </summary>
        /// <param name="page">The page number to retrieve (1-based).</param>
        /// <param name="pageLength">The number of items per page.</param>
        /// <param name="token">An optional cancellation token to cancel the operation.</param>
        /// <returns>A result containing paging information and the models for the requested page.</returns>
        Task<Result<PagingInfo<TModel>>> GetAtPageAsync(int page, int pageLength, CancellationToken? token = null);
    }
}

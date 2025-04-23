using TodoListApp.WebApp.Models;

namespace TodoListApp.WebApp.Services.Interfaces
{
    /// <summary>
    /// Defines the CRUD operations for managing entities of type <typeparamref name="TModel"/> in a web API.
    /// </summary>
    /// <typeparam name="TModel">The type of the model, which must inherit from <see cref="ServiceModel"/>.</typeparam>
    public interface ICrudWebApiService<TModel>
        where TModel : ServiceModel
    {
        /// <summary>
        /// Asynchronously adds a new model to the web API.
        /// </summary>
        /// <param name="model">The model to add.</param>
        /// <param name="token">An optional cancellation token to cancel the operation.</param>
        /// <returns>A result indicating success or failure of the operation.</returns>
        Task<Result> AddAsync(TModel model, CancellationToken? token = null);

        /// <summary>
        /// Asynchronously deletes a model by its ID.
        /// </summary>
        /// <param name="id">The ID of the model to delete.</param>
        /// <param name="token">An optional cancellation token to cancel the operation.</param>
        /// <returns>A result indicating success or failure of the operation.</returns>
        Task<Result> DeleteAsync(long id, CancellationToken? token = null);

        /// <summary>
        /// Asynchronously updates an existing model.
        /// </summary>
        /// <param name="model">The model with updated data.</param>
        /// <param name="token">An optional cancellation token to cancel the operation.</param>
        /// <returns>A result indicating success or failure of the operation.</returns>
        Task<Result> UpdateAsync(TModel model, CancellationToken? token = null);

        /// <summary>
        /// Asynchronously retrieves a model by its ID.
        /// </summary>
        /// <param name="id">The ID of the model to retrieve.</param>
        /// <param name="token">An optional cancellation token to cancel the operation.</param>
        /// <returns>A result containing the model if found, or an error message.</returns>
        Task<Result<TModel>> GetByIdAsync(long id, CancellationToken? token = null);

        /// <summary>
        /// Asynchronously retrieves all models.
        /// </summary>
        /// <param name="token">An optional cancellation token to cancel the operation.</param>
        /// <returns>A result containing a collection of models.</returns>
        Task<Result<IEnumerable<TModel>>> GetAsync(CancellationToken? token = null);
    }
}

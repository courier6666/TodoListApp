using TodoListApp.WebApi.Services.Models;

namespace TodoListApp.WebApi.Services.Interfaces
{
    /// <summary>
    /// Interface for CRUD operations on a database service that handles entities of type <typeparamref name="TModel"/>.
    /// </summary>
    /// <typeparam name="TModel">The type of the model for which the CRUD operations are defined, must inherit from <see cref="ServiceModel"/>.</typeparam>
    public interface ICrudDatabaseService<TModel>
        where TModel : ServiceModel
    {
        /// <summary>
        /// Adds a new entity to the database.
        /// </summary>
        /// <param name="entity">The entity to be added.</param>
        void Add(TModel entity);

        /// <summary>
        /// Asynchronously adds a new entity to the database.
        /// </summary>
        /// <param name="entity">The entity to be added.</param>
        /// <param name="token">A cancellation token to cancel the operation, if necessary.</param>
        /// <returns>A task representing the asynchronous operation.</returns>
        Task AddAsync(TModel entity, CancellationToken? token = default!);

        /// <summary>
        /// Deletes an entity by its identifier.
        /// </summary>
        /// <param name="id">The identifier of the entity to be deleted.</param>
        /// <returns>True if the entity was successfully deleted, otherwise false.</returns>
        bool DeleteById(long id);

        /// <summary>
        /// Updates an existing entity in the database.
        /// </summary>
        /// <param name="entity">The entity to be updated.</param>
        /// <returns>True if the entity was successfully updated, otherwise false.</returns>
        bool Update(TModel entity);

        /// <summary>
        /// Asynchronously retrieves an entity by its identifier.
        /// </summary>
        /// <param name="id">The identifier of the entity to be retrieved.</param>
        /// <param name="token">A cancellation token to cancel the operation, if necessary.</param>
        /// <returns>A task representing the asynchronous operation, with the entity if found, otherwise null.</returns>
        Task<TModel?> GetByIdAsync(long id, CancellationToken? token = default!);

        /// <summary>
        /// Asynchronously retrieves all entities.
        /// </summary>
        /// <param name="token">A cancellation token to cancel the operation, if necessary.</param>
        /// <returns>A task representing the asynchronous operation, with a collection of entities.</returns>
        Task<IEnumerable<TModel>> GetAllAsync(CancellationToken? token = default!);

        /// <summary>
        /// Asynchronously saves changes made to the entities in the database.
        /// </summary>
        /// <param name="token">A cancellation token to cancel the operation, if necessary.</param>
        /// <returns>A task representing the asynchronous save operation.</returns>
        Task SaveAsync(CancellationToken? token = default!);

        /// <summary>
        /// Saves changes made to the entities in the database synchronously.
        /// </summary>
        void Save();
    }
}

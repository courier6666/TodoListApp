using TodoListApp.WebApi.Services.Models;

namespace TodoListApp.WebApi.Services.Interfaces;
public interface ICrudDatabaseService<TModel>
    where TModel : ServiceModel
{
    void Add(TModel entity);

    Task AddAsync(TModel entity, CancellationToken? token = default!);

    bool DeleteById(long id);

    bool Update(TModel entity);

    Task<TModel?> GetByIdAsync(long id, CancellationToken? token = default!);

    Task<IEnumerable<TModel>> GetAllAsync(CancellationToken? token = default!);

    Task<IEnumerable<TModel>> GetAtPageAsync(int page, int pageLength, CancellationToken? token = default!);

    Task SaveAsync(CancellationToken? token = default!);

    void Save();
}

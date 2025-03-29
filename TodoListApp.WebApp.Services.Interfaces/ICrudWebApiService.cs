using TodoListApp.WebApp.Models;

namespace TodoListApp.WebApp.Services.Interfaces;

public interface ICrudWebApiService<TModel>
    where TModel : ServiceModel
{
    Task<Result> AddAsync(TModel model, CancellationToken? token = null);

    Task<Result> DeleteAsync(long id, CancellationToken? token = null);

    Task<Result> UpdateAsync(TModel model, CancellationToken? token = null);

    Task<Result<TModel>> GetByIdAsync(long id, CancellationToken? token = null);

    Task<Result<IEnumerable<TModel>>> GetAsync(CancellationToken? token = null);
}

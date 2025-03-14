using TodoListApp.Shared.Paging;
using TodoListApp.WebApp.Models;

namespace TodoListApp.WebApp.Services.Interfaces;

public interface ICrudWebApiService<TModel>
    where TModel : ServiceModel
{
    Task AddAsync(TModel model);

    Task DeleteAsync(long id);

    Task UpdateAsync(TModel model);

    Task<TModel> GetByIdAsync(long id);

    Task<IEnumerable<TModel>> GetAsync();

    Task<PagingInfo<TModel>> GetAtPage(int page, int pageLength);
}

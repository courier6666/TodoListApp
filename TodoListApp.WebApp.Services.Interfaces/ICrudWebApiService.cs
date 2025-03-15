using TodoListApp.SharedFeatures.Paging;
using TodoListApp.WebApp.Models;

namespace TodoListApp.WebApp.Services.Interfaces;

public interface ICrudWebApiService<TModel>
    where TModel : ServiceModel
{
    Task<Result> AddAsync(TModel model);

    Task<Result> DeleteAsync(long id);

    Task<Result> UpdateAsync(TModel model);

    Task<Result<TModel>> GetByIdAsync(long id);

    Task<Result<IEnumerable<TModel>>> GetAsync();

    Task<Result<PagingInfo<TModel>>> GetAtPage(int page, int pageLength);
}

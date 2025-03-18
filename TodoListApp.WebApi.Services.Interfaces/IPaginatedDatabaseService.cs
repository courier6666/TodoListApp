using TodoListApp.SharedFeatures.Paging;
using TodoListApp.WebApi.Services.Models;

namespace TodoListApp.WebApi.Services.Interfaces;
public interface IPaginatedDatabaseService<TModel>
    where TModel : ServiceModel
{
    Task<PagingInfo<TModel>> GetAtPageAsync(int page, int pageLength, CancellationToken? token = default!);
}

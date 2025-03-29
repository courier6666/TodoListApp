using TodoListApp.SharedFeatures.Paging;
using TodoListApp.WebApp.Models;

namespace TodoListApp.WebApp.Services.Interfaces
{
    public interface IPaginatedWebApiService<TModel>
        where TModel : ServiceModel
    {
        Task<Result<PagingInfo<TModel>>> GetAtPageAsync(int page, int pageLength, CancellationToken? token = null);
    }
}

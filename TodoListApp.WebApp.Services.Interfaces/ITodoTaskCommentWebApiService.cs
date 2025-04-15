using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TodoListApp.SharedFeatures.Paging;
using TodoListApp.WebApp.Models;

namespace TodoListApp.WebApp.Services.Interfaces
{
    public interface ITodoTaskCommentWebApiService : ICrudWebApiService<TodoTaskComment>, IPaginatedWebApiService<TodoTaskComment>
    {
        Task<Result<TodoTaskComment>> GetByIdWithTodoTaskAndListAsync(long id, CancellationToken? token = null);

        Task<Result<IEnumerable<TodoTaskComment>>> GetAllCommentsForTaskAsync(long todoTaskId, CancellationToken? token = null);

        Task<Result<PagingInfo<TodoTaskComment>>> GetAllCommentsForTaskPaginatedAsync(long todoTaskId, int page, int pageLength, CancellationToken? token = null);
    }
}

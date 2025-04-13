using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TodoListApp.SharedFeatures.Paging;
using TodoListApp.WebApi.Services.Models;

namespace TodoListApp.WebApi.Services.Interfaces
{
    public interface ITodoTaskCommentDatabaseService : IPaginatedDatabaseService<TodoTaskComment>, ICrudDatabaseService<TodoTaskComment>
    {
        Task<TodoTaskComment?> GetByIdWithTodoTaskAndTodoListAsync(long id, CancellationToken? token = null);

        Task<IEnumerable<TodoTaskComment>?> GetAllCommentsForTaskAsync(long todoTaskId, CancellationToken? token = null);

        Task<PagingInfo<TodoTaskComment>?> GetAllCommentsForTaskPaginatedAsync(long todoTaskId, int page, int pageLength, CancellationToken? token = null);
    }
}

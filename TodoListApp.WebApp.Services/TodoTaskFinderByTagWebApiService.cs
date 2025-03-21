using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TodoListApp.SharedFeatures.Paging;
using TodoListApp.WebApp.Models;
using TodoListApp.WebApp.Services.Interfaces;

namespace TodoListApp.WebApp.Services;
public class TodoTaskFinderByTagWebApiService : ITodoTaskFinderByTagWebApiService
{
    public Task<Result<IEnumerable<TodoTask>>> GetAllTodoTasksByTagIdAsync(long todoTaskTagId, CancellationToken? token = null)
    {
        throw new NotImplementedException();
    }

    public Task<Result<PagingInfo<TodoTask>>> GetAllTodoTasksByTagIdPaginatedAsync(long todoTaskTagId, int page, int pageLength, CancellationToken? token = null)
    {
        throw new NotImplementedException();
    }

    public Task<Result<IEnumerable<TodoTask>>> GetAllTodoTasksByTagNameAsync(string todoTaskTagName, CancellationToken? token = null)
    {
        throw new NotImplementedException();
    }

    public Task<Result<PagingInfo<TodoTask>>> GetAllTodoTasksByTagNamePaginatedAsync(string todoTaskTagName, int page, int pageLength, CancellationToken? token = null)
    {
        throw new NotImplementedException();
    }
}

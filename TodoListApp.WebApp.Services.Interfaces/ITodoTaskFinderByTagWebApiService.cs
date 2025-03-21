using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TodoListApp.SharedFeatures.Paging;
using TodoListApp.WebApp.Models;

namespace TodoListApp.WebApp.Services.Interfaces;
public interface ITodoTaskFinderByTagWebApiService
{
    Task<Result<IEnumerable<TodoTask>>> GetAllTodoTasksByTagIdAsync(long todoTaskTagId, CancellationToken? token = null);

    Task<Result<PagingInfo<TodoTask>>> GetAllTodoTasksByTagIdPaginatedAsync(long todoTaskTagId, int page, int pageLength, CancellationToken? token = null);

    Task<Result<IEnumerable<TodoTask>>> GetAllTodoTasksByTagNameAsync(string todoTaskTagName, CancellationToken? token = null);

    Task<Result<PagingInfo<TodoTask>>> GetAllTodoTasksByTagNamePaginatedAsync(string todoTaskTagName, int page, int pageLength, CancellationToken? token = null);
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TodoListApp.SharedFeatures.Paging;
using TodoListApp.WebApi.Models;

namespace TodoListApp.WebApi.Services.Interfaces;
public interface IPaginatedDatabaseService<TModel>
    where TModel : ServiceModel
{
    Task<PagingInfo<TModel>> GetAtPageAsync(int page, int pageLength, CancellationToken? token = default!);
}

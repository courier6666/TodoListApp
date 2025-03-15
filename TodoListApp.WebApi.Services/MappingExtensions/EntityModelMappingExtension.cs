using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TodoListApp.DatabaseAccess.Entities;
using TodoListApp.WebApi.Models;

namespace TodoListApp.WebApi.Services.MappingExtensions;

public static class EntityModelMappingExtension
{
    public static TodoList MapToTodoList(this TodoListEntity entity)
    {
        return new TodoList()
        {
            Id = entity.Id,
            Title = entity.Title,
            Description = entity.Description,
            Tasks = entity.Tasks?.Select(t => t.MapToTodoTask()).ToList() ?? null!
        };
    }

    public static TodoTask MapToTodoTask(this TodoTaskEntity entity)
    {

    }
}

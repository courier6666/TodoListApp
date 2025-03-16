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

    public static TodoListEntity MapToTodoListEntity(this TodoList todoList)
    {
        return new TodoListEntity()
        {
            Id = todoList.Id,
            Title = todoList.Title,
            Description = todoList.Description,
        };
    }

    public static void MapToExistingTodoListEntity(this TodoList todoList, TodoListEntity entity)
    {
        entity.Title = todoList.Title;
        entity.Description = todoList.Description;
    }

    public static TodoTask MapToTodoTask(this TodoTaskEntity entity)
    {
        return new TodoTask()
        {
            Id = entity.Id,
            AssigneeId = entity.AssigneeId,
            CreatedDate = entity.CreatedDate,
            Description = entity.Description,
            StatusId = entity.StatusId,
            Status = new TodoTaskStatus() { Id = entity.StatusId, Status = entity.Status.StatusName, },
            TaskDueDate = entity.TaskDueDate,
            Title = entity.Title,
            TodoListId = entity.Id,
            IsOverDue = entity.TaskDueDate <= DateTime.Now,
        };
    }

    public static void MapToExistingTodoTaskEntity(this TodoTask todoTask, TodoTaskEntity entity,  bool ignoreStatusProperty = true)
    {
        entity.Id = todoTask.Id;
        entity.AssigneeId = todoTask.AssigneeId;
        entity.CreatedDate = todoTask.CreatedDate;
        entity.Description = todoTask.Description;
        entity.StatusId = todoTask.StatusId;

        if (ignoreStatusProperty)
        {
            entity.Status = new TodoTaskStatusEntity() { Id = todoTask.StatusId, StatusName = todoTask.Status.Status, };
        }

        entity.TaskDueDate = todoTask.TaskDueDate;
        entity.Title = todoTask.Title;
        entity.TodoListId = todoTask.Id;
    }

    public static TodoTaskEntity MapToTodoTaskEntity(this TodoTask todoTask)
    {
        return new TodoTaskEntity()
        {
            Id = todoTask.Id,
            AssigneeId = todoTask.AssigneeId,
            CreatedDate = todoTask.CreatedDate,
            Description = todoTask.Description,
            StatusId = todoTask.StatusId,
            TaskDueDate = todoTask.TaskDueDate,
            Title = todoTask.Title,
            TodoListId = todoTask.Id,
        };
    }
}

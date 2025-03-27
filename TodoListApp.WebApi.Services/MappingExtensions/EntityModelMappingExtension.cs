using TodoListApp.DatabaseAccess.Entities;
using TodoListApp.WebApi.Services.Models;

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
            Tasks = entity.Tasks?.Select(t => t.MapToTodoTask()).ToList() ?? null!,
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
            TodoListId = entity.TodoListId,
            IsOverDue = entity.TaskDueDate <= DateTime.Now,
            Tags = entity.Tags.Select(t => new TodoTaskTag()
            {
                Id = t.Id,
                TagName = t.TagName,
            }).ToList(),
        };
    }

    public static void MapToExistingTodoTaskEntity(this TodoTask todoTask, TodoTaskEntity entity, bool ignoreStatusProperty = true)
    {
        entity.Id = todoTask.Id;
        entity.AssigneeId = todoTask.AssigneeId;
        entity.CreatedDate = todoTask.CreatedDate;
        entity.Description = todoTask.Description;
        entity.StatusId = todoTask.StatusId;

        if (!ignoreStatusProperty)
        {
            entity.Status = new TodoTaskStatusEntity() { Id = todoTask.StatusId, StatusName = todoTask.Status.Status, };
        }

        entity.TaskDueDate = todoTask.TaskDueDate;
        entity.Title = todoTask.Title;
        entity.TodoListId = todoTask.TodoListId;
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
            TodoListId = todoTask.TodoListId,
            Tags = todoTask.Tags?.Select(t => new TodoTaskTagEntity()
            {
                Id = t.Id,
                TagName = t.TagName,
            }).ToList() ?? null!,
        };
    }

    public static TodoTaskEntity MapToTodoTaskEntityNoTags(this TodoTask todoTask)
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
            TodoListId = todoTask.TodoListId,
        };
    }

    public static TodoTaskTag MapToTodoTaskTag(this TodoTaskTagEntity tag)
    {
        return new TodoTaskTag()
        {
            Id = tag.Id,
            TagName = tag.TagName,
            Tasks = tag.Tasks?.Select(t => t.MapToTodoTask()).ToList() ?? null!,
        };
    }

    public static TodoTaskTagEntity MapToTodoTaskTag(this TodoTaskTag tag)
    {
        return new TodoTaskTagEntity()
        {
            Id = tag.Id,
            TagName = tag.TagName,
            Tasks = tag.Tasks?.Select(t => t.MapToTodoTaskEntity()).ToList() ?? null!,
        };
    }
}

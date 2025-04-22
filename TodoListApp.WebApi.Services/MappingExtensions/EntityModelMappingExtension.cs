using TodoListApp.DatabaseAccess.Entities;
using TodoListApp.WebApi.Services.Models;

namespace TodoListApp.WebApi.Services.MappingExtensions;

public static class EntityModelMappingExtension
{
    public static TodoList MapToTodoListOnly(this TodoListEntity entity)
    {
        ArgumentNullException.ThrowIfNull(entity);

        return new TodoList()
        {
            Id = entity.Id,
            Title = entity.Title,
            Description = entity.Description,
            AuthorId = entity.AuthorId,
        };
    }

    public static TodoList MapToTodoList(this TodoListEntity entity)
    {
        ArgumentNullException.ThrowIfNull(entity);

        return new TodoList()
        {
            Id = entity.Id,
            Title = entity.Title,
            Description = entity.Description,
            AuthorId = entity.AuthorId,
            Tasks = entity.Tasks?.Select(t => t.MapToTodoTask()).ToList() ?? null!,
        };
    }

    public static TodoListEntity MapToTodoListEntity(this TodoList todoList)
    {
        ArgumentNullException.ThrowIfNull(todoList);

        return new TodoListEntity()
        {
            Id = todoList.Id,
            Title = todoList.Title,
            AuthorId = todoList.AuthorId,
            Description = todoList.Description,
        };
    }

    public static void MapToExistingTodoListEntity(this TodoList todoList, TodoListEntity entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        ArgumentNullException.ThrowIfNull(todoList);

        entity.Title = todoList.Title;
        entity.Description = todoList.Description;
        entity.AuthorId = todoList.AuthorId;
    }

    public static TodoTask MapToTodoTask(this TodoTaskEntity entity)
    {
        ArgumentNullException.ThrowIfNull(entity);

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
            Tags = entity.Tags?.Select(t => new TodoTaskTag()
            {
                Id = t.Id,
                TagName = t.TagName,
            }).ToList() ?? null!,
            Comments = entity.Comments?.Select(c => c.MapToTodoTaskCommentOnly()).ToList() ?? null!,
        };
    }

    public static TodoTask MapToTodoTaskNoCommentsWithList(this TodoTaskEntity entity)
    {
        ArgumentNullException.ThrowIfNull(entity);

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
            TodoList = entity.TodoList?.MapToTodoListOnly() ?? null!,
            Tags = entity.Tags?.Select(t => new TodoTaskTag()
            {
                Id = t.Id,
                TagName = t.TagName,
            }).ToList() ?? null!,
        };
    }

    public static TodoTask MapToTodoTaskWithList(this TodoTaskEntity entity)
    {
        ArgumentNullException.ThrowIfNull(entity);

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
            TodoList = entity.TodoList?.MapToTodoListOnly() ?? null!,
            Tags = entity.Tags?.Select(t => new TodoTaskTag()
            {
                Id = t.Id,
                TagName = t.TagName,
            }).ToList() ?? null!,
            Comments = entity.Comments?.Select(c => c.MapToTodoTaskCommentOnly()).ToList() ?? null!,
        };
    }

    public static void MapToExistingTodoTaskEntity(this TodoTask todoTask, TodoTaskEntity entity, bool ignoreStatusProperty = true)
    {
        ArgumentNullException.ThrowIfNull(entity);
        ArgumentNullException.ThrowIfNull(todoTask);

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
        ArgumentNullException.ThrowIfNull(todoTask);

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
        ArgumentNullException.ThrowIfNull(todoTask);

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
            Tags = new List<TodoTaskTagEntity>(), // Initialize with an empty list
        };
    }

    public static TodoTaskTag MapToTodoTaskTag(this TodoTaskTagEntity tag)
    {
        ArgumentNullException.ThrowIfNull(tag);

        return new TodoTaskTag()
        {
            Id = tag.Id,
            TagName = tag.TagName,
            Tasks = tag.Tasks?.Select(t => t.MapToTodoTask()).ToList() ?? null!,
        };
    }

    public static TodoTaskTagEntity MapToTodoTaskTag(this TodoTaskTag tag)
    {
        ArgumentNullException.ThrowIfNull(tag);

        return new TodoTaskTagEntity()
        {
            Id = tag.Id,
            TagName = tag.TagName,
        };
    }

    public static TodoTaskComment MapToTodoTaskComment(this TodoTaskCommentEntity comment)
    {
        ArgumentNullException.ThrowIfNull(comment);

        return new TodoTaskComment()
        {
            Id = comment.Id,
            Content = comment.Content,
            CreatedAt = comment.CreatedAt,
            TaskId = comment.TaskId,
            AuthorId = comment.AuthorId,
            Task = comment.Task?.MapToTodoTaskNoCommentsWithList() ?? null!,
        };
    }

    public static TodoTaskComment MapToTodoTaskCommentOnly(this TodoTaskCommentEntity comment)
    {
        ArgumentNullException.ThrowIfNull(comment);

        return new TodoTaskComment()
        {
            Id = comment.Id,
            Content = comment.Content,
            CreatedAt = comment.CreatedAt,
            TaskId = comment.TaskId,
            AuthorId = comment.AuthorId,
        };
    }

    public static TodoTaskCommentEntity MapToTodoTaskCommentEntity(this TodoTaskComment comment)
    {
        ArgumentNullException.ThrowIfNull(comment);

        var newCommentEntity = new TodoTaskCommentEntity()
        {
            Id = comment.Id,
            Content = comment.Content,
            TaskId = comment.TaskId,
            AuthorId = comment.AuthorId,
        };

        if (comment.CreatedAt != null)
        {
            newCommentEntity.CreatedAt = comment.CreatedAt.Value;
        }

        return newCommentEntity;
    }

    public static void MapToExistingTodoTaskCommentEntity(this TodoTaskComment comment, TodoTaskCommentEntity entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        ArgumentNullException.ThrowIfNull(comment);

        entity.Id = comment.Id;
        entity.Content = comment.Content;
        entity.CreatedAt = comment.CreatedAt ?? entity.CreatedAt;
        entity.TaskId = comment.TaskId;
        entity.AuthorId = comment.AuthorId;
    }
}

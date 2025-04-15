using TodoListApp.WebApp.Models;
using TodoListApp.WebApp.Models.Api;

namespace TodoListApp.WebApp.Services.MappingExtensions;
public static class ApiModelMappingExtensions
{
    public static TodoList MapToTodoList(this TodoListWebApiModel todoListWebApiModel)
    {
        ArgumentNullException.ThrowIfNull(todoListWebApiModel);

        return new TodoList()
        {
            Id = todoListWebApiModel.Id ?? 0,
            Title = todoListWebApiModel.Title,
            Description = todoListWebApiModel.Description,
            AuthorId = todoListWebApiModel.AuthorId,
            IsAllowedToEdit = todoListWebApiModel.IsAllowedToEdit,
            Tasks = todoListWebApiModel.Tasks?.Select(t => t.MapToTodoTask()).ToList() ?? null!,
        };
    }

    public static TodoListWebApiModel MapToTodoListWebApiModel(this TodoList todoList)
    {
        ArgumentNullException.ThrowIfNull(todoList);

        return new TodoListWebApiModel()
        {
            Id = todoList.Id,
            Title = todoList.Title,
            Description = todoList.Description,
            AuthorId = todoList.AuthorId,
            Tasks = todoList.Tasks?.Select(t => t.MapToTodoTaskWebApiModel()).ToList() ?? null!,
        };
    }

    public static TodoTask MapToTodoTask(this TodoTaskWebApiModel todoTaskWebApiModel)
    {
        ArgumentNullException.ThrowIfNull(todoTaskWebApiModel);

        return new TodoTask()
        {
            Id = todoTaskWebApiModel.Id ?? 0,
            Title = todoTaskWebApiModel.Title,
            Description = todoTaskWebApiModel.Description,
            AssigneeId = todoTaskWebApiModel.AssigneeId,
            CreatedDate = todoTaskWebApiModel.CreatedDate,
            TaskDueDate = todoTaskWebApiModel.TaskDueDate,
            StatusId = todoTaskWebApiModel.StatusId,
            Status = (todoTaskWebApiModel.Status == null) ? null! : new TodoTaskStatus()
            {
                Id = todoTaskWebApiModel.StatusId,
                Status = todoTaskWebApiModel.Status.Status,
            },
            TodoListId = todoTaskWebApiModel.TodoListId,
            IsOverDue = todoTaskWebApiModel.IsOverDue,
            Tags = todoTaskWebApiModel.Tags?.Select(t => t.MapToTodoTaskTag()).ToList() ?? null!,
            Comments = todoTaskWebApiModel.Comments?.Select(c => c.MapToTodoTaskComment()).ToList() ?? null!,
        };
    }

    public static TodoTask MapToTodoTaskWithList(this TodoTaskWebApiModel todoTaskWebApiModel)
    {
        ArgumentNullException.ThrowIfNull(todoTaskWebApiModel);

        return new TodoTask()
        {
            Id = todoTaskWebApiModel.Id ?? 0,
            Title = todoTaskWebApiModel.Title,
            Description = todoTaskWebApiModel.Description,
            AssigneeId = todoTaskWebApiModel.AssigneeId,
            CreatedDate = todoTaskWebApiModel.CreatedDate,
            TaskDueDate = todoTaskWebApiModel.TaskDueDate,
            StatusId = todoTaskWebApiModel.StatusId,
            TodoList = todoTaskWebApiModel.TodoList?.MapToTodoList() ?? null!,
            Status = (todoTaskWebApiModel.Status == null) ? null! : new TodoTaskStatus()
            {
                Id = todoTaskWebApiModel.StatusId,
                Status = todoTaskWebApiModel.Status.Status,
            },
            TodoListId = todoTaskWebApiModel.TodoListId,
            IsOverDue = todoTaskWebApiModel.IsOverDue,
            Tags = todoTaskWebApiModel.Tags?.Select(t => t.MapToTodoTaskTag()).ToList() ?? null!,
            Comments = todoTaskWebApiModel.Comments?.Select(c => c.MapToTodoTaskComment()).ToList() ?? null!,
        };
    }

    public static TodoTaskWebApiModel MapToTodoTaskWebApiModel(this TodoTask todoTask)
    {
        ArgumentNullException.ThrowIfNull(todoTask);

        return new TodoTaskWebApiModel()
        {
            Id = todoTask.Id,
            Title = todoTask.Title,
            Description = todoTask.Description,
            AssigneeId = todoTask.AssigneeId,
            CreatedDate = todoTask.CreatedDate,
            TaskDueDate = todoTask.TaskDueDate,
            StatusId = todoTask.StatusId,
            Status = (todoTask.Status == null) ? null! : new TodoTaskStatusWebApiModel()
            {
                Id = todoTask.StatusId,
                Status = todoTask.Status.Status,
            },
            TodoListId = todoTask.TodoListId,
            IsOverDue = todoTask.IsOverDue,
            Tags = todoTask.Tags?.Select(t => t.MapToTodoTaskTagWebApiModel()).ToList() ?? null!,
            Comments = todoTask.Comments?.Select(c => c.MapTodoTaskCommentWebApiModel()).ToList() ?? null!,
        };
    }

    public static TodoTaskTag MapToTodoTaskTag(this TodoTaskTagWebApiModel todoTaskTagWebApiModel)
    {
        ArgumentNullException.ThrowIfNull(todoTaskTagWebApiModel);

        return new TodoTaskTag()
        {
            Id = todoTaskTagWebApiModel.Id ?? 0,
            TagName = todoTaskTagWebApiModel.TagName,
            Tasks = todoTaskTagWebApiModel.Tasks?.Select(t => t.MapToTodoTask()).ToList() ?? null!,
        };
    }

    public static TodoTaskTagWebApiModel MapToTodoTaskTagWebApiModel(this TodoTaskTag todoTaskTag)
    {
        ArgumentNullException.ThrowIfNull(todoTaskTag);

        return new TodoTaskTagWebApiModel()
        {
            Id = todoTaskTag.Id,
            TagName = todoTaskTag.TagName,
            Tasks = todoTaskTag.Tasks?.Select(t => t.MapToTodoTaskWebApiModel()).ToList() ?? null!,
        };
    }

    public static TodoTaskComment MapToTodoTaskComment(this TodoTaskCommentWebApiModel todoTaskCommentWebApiModel)
    {
        ArgumentNullException.ThrowIfNull(todoTaskCommentWebApiModel);

        return new TodoTaskComment()
        {
            Id = todoTaskCommentWebApiModel.Id ?? 0,
            AuthorId = todoTaskCommentWebApiModel.AuthorId,
            Content = todoTaskCommentWebApiModel.Content,
            CreatedAt = todoTaskCommentWebApiModel.CreatedAt,
            TaskId = todoTaskCommentWebApiModel.TaskId,
        };
    }

    public static TodoTaskComment MapToTodoTaskCommentWithTaskAndList(this TodoTaskCommentWebApiModel todoTaskCommentWebApiModel)
    {
        ArgumentNullException.ThrowIfNull(todoTaskCommentWebApiModel);

        return new TodoTaskComment()
        {
            Id = todoTaskCommentWebApiModel.Id ?? 0,
            AuthorId = todoTaskCommentWebApiModel.AuthorId,
            Content = todoTaskCommentWebApiModel.Content,
            CreatedAt = todoTaskCommentWebApiModel.CreatedAt,
            TaskId = todoTaskCommentWebApiModel.TaskId,
            Task = todoTaskCommentWebApiModel.Task?.MapToTodoTaskWithList() ?? null!,
        };
    }

    public static TodoTaskCommentWebApiModel MapTodoTaskCommentWebApiModel(this TodoTaskComment todoTaskComment)
    {
        ArgumentNullException.ThrowIfNull(todoTaskComment);

        return new TodoTaskCommentWebApiModel()
        {
            Id = todoTaskComment.Id,
            AuthorId = todoTaskComment.AuthorId,
            Content = todoTaskComment.Content,
            CreatedAt = todoTaskComment.CreatedAt,
            TaskId = todoTaskComment.TaskId,
        };
    }
}

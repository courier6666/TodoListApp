using TodoListApp.WebApi.Models;
using TodoListApp.WebApp.Models;
using TodoListApp.WebApp.Services.MappingExtensions;

namespace TodoListApp.WebApp.MappingExtension;

public static class WebAppModelMappingExtensions
{
    public static TodoListModel MapToTodoListModel(this TodoList todoList)
    {
        ArgumentNullException.ThrowIfNull(todoList);

        return new TodoListModel()
        {
            Id = todoList.Id,
            Title = todoList.Title,
            Description = todoList.Description,
            AuthorId = todoList.AuthorId,
            IsAllowedToEdit = todoList.IsAllowedToEdit,
            Tasks = todoList.Tasks?.Select(t => t.MapTodoTaskModel()).ToList() ?? null!,
        };
    }

    public static TodoList MapToTodoList(this TodoListModel todoListModel)
    {
        ArgumentNullException.ThrowIfNull(todoListModel);

        return new TodoList()
        {
            Id = todoListModel.Id ?? 0,
            Title = todoListModel.Title,
            Description = todoListModel.Description,
            AuthorId = todoListModel.AuthorId,
            IsAllowedToEdit = todoListModel.IsAllowedToEdit,
            Tasks = todoListModel.Tasks?.Select(t => t.MapTodoTask()).ToList() ?? null!,
        };
    }

    public static TodoTaskModel MapTodoTaskModel(this TodoTask todoTask)
    {
        ArgumentNullException.ThrowIfNull(todoTask);

        return new TodoTaskModel()
        {
            Id = todoTask.Id,
            Title = todoTask.Title,
            Description = todoTask.Description,
            AssigneeId = todoTask.AssigneeId,
            CreatedDate = todoTask.CreatedDate,
            TaskDueDate = todoTask.TaskDueDate,
            IsOverDue = todoTask.IsOverDue,
            StatusId = todoTask.StatusId,
            TodoListId = todoTask.TodoListId,
            Status = todoTask.Status == null ? null! : new TodoTaskStatusModel() { Id = todoTask.StatusId, Status = todoTask.Status.Status },
            Tags = todoTask.Tags?.Select(t => t.MapToTodoTaskTagModel()).ToList() ?? null!,
            Comments = todoTask.Comments?.Select(c => c.MapToTodoTaskCommentModel()).ToList() ?? null!,
        };
    }

    public static TodoTaskModel MapTodoTaskModelOnly(this TodoTask todoTask)
    {
        ArgumentNullException.ThrowIfNull(todoTask);

        return new TodoTaskModel()
        {
            Id = todoTask.Id,
            Title = todoTask.Title,
            Description = todoTask.Description,
            AssigneeId = todoTask.AssigneeId,
            CreatedDate = todoTask.CreatedDate,
            TaskDueDate = todoTask.TaskDueDate,
            IsOverDue = todoTask.IsOverDue,
            StatusId = todoTask.StatusId,
            TodoListId = todoTask.TodoListId,
            Status = todoTask.Status == null ? null! : new TodoTaskStatusModel() { Id = todoTask.StatusId, Status = todoTask.Status.Status },
            Tags = todoTask.Tags?.Select(t => t.MapToTodoTaskTagModel()).ToList() ?? null!,
        };
    }

    public static TodoTaskModel MapTodoTaskModelWithList(this TodoTask todoTask)
    {
        ArgumentNullException.ThrowIfNull(todoTask);

        return new TodoTaskModel()
        {
            Id = todoTask.Id,
            Title = todoTask.Title,
            Description = todoTask.Description,
            AssigneeId = todoTask.AssigneeId,
            CreatedDate = todoTask.CreatedDate,
            TaskDueDate = todoTask.TaskDueDate,
            IsOverDue = todoTask.IsOverDue,
            StatusId = todoTask.StatusId,
            TodoListId = todoTask.TodoListId,
            TodoList = todoTask.TodoList?.MapToTodoListModel() ?? null!,
            Status = todoTask.Status == null ? null! : new TodoTaskStatusModel() { Id = todoTask.StatusId, Status = todoTask.Status.Status },
            Tags = todoTask.Tags?.Select(t => t.MapToTodoTaskTagModel()).ToList() ?? null!,
            Comments = todoTask.Comments?.Select(c => c.MapToTodoTaskCommentModel()).ToList() ?? null!,
        };
    }

    public static TodoTask MapTodoTask(this TodoTaskModel todoTaskModel)
    {
        ArgumentNullException.ThrowIfNull(todoTaskModel);

        return new TodoTask()
        {
            Id = todoTaskModel.Id ?? 0,
            Title = todoTaskModel.Title,
            Description = todoTaskModel.Description,
            AssigneeId = todoTaskModel.AssigneeId,
            CreatedDate = todoTaskModel.CreatedDate,
            TaskDueDate = todoTaskModel.TaskDueDate,
            IsOverDue = todoTaskModel.IsOverDue,
            StatusId = todoTaskModel.StatusId,
            TodoListId = todoTaskModel.TodoListId,
            Status = todoTaskModel.Status == null ? null! : new TodoTaskStatus() { Id = todoTaskModel.StatusId, Status = todoTaskModel.Status.Status },
            Tags = todoTaskModel.Tags?.Select(t => t.MapToTodoTaskTag()).ToList() ?? null!,
            Comments = todoTaskModel.Comments?.Select(c => c.MapToTodoTaskComment()).ToList() ?? null!,
        };
    }

    public static TodoTaskTagModel MapToTodoTaskTagModel(this TodoTaskTag todoTaskTag)
    {
        ArgumentNullException.ThrowIfNull(todoTaskTag);

        return new TodoTaskTagModel()
        {
            Id = todoTaskTag.Id,
            TagName = todoTaskTag.TagName,
            Tasks = todoTaskTag.Tasks?.Select(t => t.MapTodoTaskModel()).ToList() ?? null!,
        };
    }

    public static TodoTaskTag MapToTodoTaskTag(this TodoTaskTagModel todoTaskTagModel)
    {
        ArgumentNullException.ThrowIfNull(todoTaskTagModel);

        return new TodoTaskTag()
        {
            Id = todoTaskTagModel.Id ?? 0,
            TagName = todoTaskTagModel.TagName,
            Tasks = todoTaskTagModel.Tasks?.Select(t => t.MapTodoTask()).ToList() ?? null!,
        };
    }

    public static TodoTaskCommentModel MapToTodoTaskCommentModel(this TodoTaskComment todoTaskComment)
    {
        ArgumentNullException.ThrowIfNull(todoTaskComment);

        return new TodoTaskCommentModel()
        {
            Id = todoTaskComment.Id,
            AuthorId = todoTaskComment.AuthorId,
            Content = todoTaskComment.Content,
            CreatedAt = todoTaskComment.CreatedAt,
            TaskId = todoTaskComment.TaskId,
        };
    }

    public static TodoTaskComment MapToTodoTaskComment(this TodoTaskCommentModel todoTaskCommentModel)
    {
        ArgumentNullException.ThrowIfNull(todoTaskCommentModel);

        return new TodoTaskComment()
        {
            Id = todoTaskCommentModel.Id ?? 0,
            AuthorId = todoTaskCommentModel.AuthorId,
            Content = todoTaskCommentModel.Content,
            CreatedAt = todoTaskCommentModel.CreatedAt,
            TaskId = todoTaskCommentModel.TaskId,
        };
    }
}

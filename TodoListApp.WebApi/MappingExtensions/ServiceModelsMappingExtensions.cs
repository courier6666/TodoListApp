using TodoListApp.DatabaseAccess.Entities;
using TodoListApp.WebApi.Models;
using TodoListApp.WebApi.Services.Models;

namespace TodoListApp.WebApi.MappingExtensions;

public static class ServiceModelsMappingExtensions
{
    public static TodoListModel MapToTodoListModel(this TodoList todoList)
    {
        ArgumentNullException.ThrowIfNull(todoList);

        return new TodoListModel()
        {
            Id = todoList.Id,
            Title = todoList.Title,
            Description = todoList.Description,
            Tasks = todoList.Tasks?.Select(t => t.MapToTodoTaskModel()) ?? null!,
            AuthorId = todoList.AuthorId,
            IsAllowedToEdit = todoList.IsAllowedToEdit,
        };
    }

    public static TodoTaskModel MapToTodoTaskModel(this TodoTask todoTask)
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
            TodoListId = todoTask.TodoListId,
            TodoList = todoTask.TodoList?.MapToTodoListModel() ?? null!,
            StatusId = todoTask.StatusId,
            Status = todoTask.Status == null ? null! : new TodoTaskStatusModel() { Id = todoTask.StatusId, Status = todoTask.Status.Status, },
            IsOverDue = todoTask.IsOverDue,
            Tags = todoTask.Tags?.Select(t => t.MapToTodoTaskTagModel()).ToList() ?? null!,
            Comments = todoTask.Comments?.Select(c => c.MapToTodoTaskCommentModel()).ToList() ?? null!,
        };
    }


    public static TodoTaskTagModel MapToTodoTaskTagModel(this TodoTaskTag todoTaskTag)
    {
        ArgumentNullException.ThrowIfNull(todoTaskTag);

        return new TodoTaskTagModel()
        {
            Id = todoTaskTag.Id,
            TagName = todoTaskTag.TagName,
            Tasks = todoTaskTag.Tasks?.Select(t => t.MapToTodoTaskModel()).ToList() ?? null!,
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
            Task = todoTaskComment.Task?.MapToTodoTaskModel() ?? null!,
        };
    }

    public static TodoTask MapToTodoTask(this TodoTaskModel todoTaskModel)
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
            StatusId = todoTaskModel.StatusId,
            TodoListId = todoTaskModel.TodoListId,
            Status = todoTaskModel.Status == null ? null! : new TodoTaskStatus() { Id = todoTaskModel.StatusId, Status = todoTaskModel.Status.Status, },
            IsOverDue = todoTaskModel.IsOverDue,
            Tags = todoTaskModel.Tags?.Select(t => t.MaptToTodoTaskTag()).ToList() ?? null!,
            Comments = todoTaskModel.Comments?.Select(c => c.MapToTodoTaskComment()).ToList() ?? null!,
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
            Tasks = todoListModel.Tasks?.Select(t => t.MapToTodoTask()).ToList() ?? null!,
            IsAllowedToEdit = todoListModel.IsAllowedToEdit,
        };
    }

    public static TodoTaskTag MaptToTodoTaskTag(this TodoTaskTagModel todoTaskTagModel)
    {
        ArgumentNullException.ThrowIfNull(todoTaskTagModel);

        return new TodoTaskTag()
        {
            Id = todoTaskTagModel.Id ?? 0,
            TagName = todoTaskTagModel.TagName,
            Tasks = todoTaskTagModel.Tasks?.Select(t => t.MapToTodoTask()).ToList() ?? null!,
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

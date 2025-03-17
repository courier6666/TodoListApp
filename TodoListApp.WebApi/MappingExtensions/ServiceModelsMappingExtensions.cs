using TodoListApp.WebApi.Models;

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
            Status = new TodoTaskStatusModel() { Id = todoTask.Id, Status = todoTask.Status.Status, },
            IsOverDue = todoTask.IsOverDue,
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
            Status = new TodoTaskStatus() { Id = todoTaskModel.Id ?? 0, Status = todoTaskModel.Status.Status, },
            IsOverDue = todoTaskModel.IsOverDue,
        };
    }

    public static TodoList MapToTodoTask(this TodoListModel todoListModel)
    {
        ArgumentNullException.ThrowIfNull(todoListModel);

        return new TodoList()
        {
            Id = todoListModel.Id ?? 0,
            Title = todoListModel.Title,
            Description = todoListModel.Description,
            Tasks = todoListModel.Tasks?.Select(t => t.MapToTodoTask()).ToList() ?? null!,
        };
    }
}

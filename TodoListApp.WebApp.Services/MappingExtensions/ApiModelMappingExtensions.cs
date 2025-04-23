using TodoListApp.WebApp.Models;
using TodoListApp.WebApp.Models.Api;

namespace TodoListApp.WebApp.Services.MappingExtensions
{
    /// <summary>
    /// Extension methods for mapping between API models and service models for TodoList and related entities.
    /// </summary>
    public static class ApiModelMappingExtensions
    {
        /// <summary>
        /// Maps a TodoListWebApiModel to a TodoList service model.
        /// </summary>
        /// <param name="todoListWebApiModel">The TodoListWebApiModel to map.</param>
        /// <returns>A mapped TodoList service model.</returns>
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

        /// <summary>
        /// Maps a TodoList service model to a TodoListWebApiModel.
        /// </summary>
        /// <param name="todoList">The TodoList service model to map.</param>
        /// <returns>A mapped TodoListWebApiModel.</returns>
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

        /// <summary>
        /// Maps a TodoTaskWebApiModel to a TodoTask service model.
        /// </summary>
        /// <param name="todoTaskWebApiModel">The TodoTaskWebApiModel to map.</param>
        /// <returns>A mapped TodoTask service model.</returns>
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

        /// <summary>
        /// Maps a TodoTaskWebApiModel to a TodoTask service model with a populated TodoList.
        /// </summary>
        /// <param name="todoTaskWebApiModel">The TodoTaskWebApiModel to map.</param>
        /// <returns>A mapped TodoTask service model with a populated TodoList.</returns>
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

        /// <summary>
        /// Maps a TodoTask service model to a TodoTaskWebApiModel.
        /// </summary>
        /// <param name="todoTask">The TodoTask service model to map.</param>
        /// <returns>A mapped TodoTaskWebApiModel.</returns>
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

        /// <summary>
        /// Maps a TodoTaskTagWebApiModel to a TodoTaskTag service model.
        /// </summary>
        /// <param name="todoTaskTagWebApiModel">The TodoTaskTagWebApiModel to map.</param>
        /// <returns>A mapped TodoTaskTag service model.</returns>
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

        /// <summary>
        /// Maps a TodoTaskTag service model to a TodoTaskTagWebApiModel.
        /// </summary>
        /// <param name="todoTaskTag">The TodoTaskTag service model to map.</param>
        /// <returns>A mapped TodoTaskTagWebApiModel.</returns>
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

        /// <summary>
        /// Maps a TodoTaskCommentWebApiModel to a TodoTaskComment service model.
        /// </summary>
        /// <param name="todoTaskCommentWebApiModel">The TodoTaskCommentWebApiModel to map.</param>
        /// <returns>A mapped TodoTaskComment service model.</returns>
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

        /// <summary>
        /// Maps a TodoTaskCommentWebApiModel to a TodoTaskComment service model with populated task and list information.
        /// </summary>
        /// <param name="todoTaskCommentWebApiModel">The TodoTaskCommentWebApiModel to map.</param>
        /// <returns>A mapped TodoTaskComment service model with populated task and list information.</returns>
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

        /// <summary>
        /// Maps a TodoTaskComment service model to a TodoTaskCommentWebApiModel.
        /// </summary>
        /// <param name="todoTaskComment">The TodoTaskComment service model to map.</param>
        /// <returns>A mapped TodoTaskCommentWebApiModel.</returns>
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
}

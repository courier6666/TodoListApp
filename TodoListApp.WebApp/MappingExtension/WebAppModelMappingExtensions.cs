using TodoListApp.WebApi.Models;
using TodoListApp.WebApp.Models;
using TodoListApp.WebApp.Services.MappingExtensions;

namespace TodoListApp.WebApp.MappingExtension
{
    /// <summary>
    /// Provides extension methods for mapping between domain models and API models.
    /// </summary>
    public static class WebAppModelMappingExtensions
    {
        /// <summary>
        /// Maps a <see cref="TodoList"/> domain model to a <see cref="TodoListModel"/> API model.
        /// </summary>
        /// <param name="todoList">The <see cref="TodoList"/> domain model to map.</param>
        /// <returns>The mapped <see cref="TodoListModel"/> API model.</returns>
        /// <exception cref="ArgumentNullException">Thrown if the <paramref name="todoList"/> is null.</exception>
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

        /// <summary>
        /// Maps a <see cref="TodoListModel"/> API model to a <see cref="TodoList"/> domain model.
        /// </summary>
        /// <param name="todoListModel">The <see cref="TodoListModel"/> API model to map.</param>
        /// <returns>The mapped <see cref="TodoList"/> domain model.</returns>
        /// <exception cref="ArgumentNullException">Thrown if the <paramref name="todoListModel"/> is null.</exception>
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

        /// <summary>
        /// Maps a <see cref="TodoTask"/> domain model to a <see cref="TodoTaskModel"/> API model.
        /// </summary>
        /// <param name="todoTask">The <see cref="TodoTask"/> domain model to map.</param>
        /// <returns>The mapped <see cref="TodoTaskModel"/> API model.</returns>
        /// <exception cref="ArgumentNullException">Thrown if the <paramref name="todoTask"/> is null.</exception>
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

        /// <summary>
        /// Maps a <see cref="TodoTask"/> domain model to a simplified <see cref="TodoTaskModel"/> API model without comments and tags.
        /// </summary>
        /// <param name="todoTask">The <see cref="TodoTask"/> domain model to map.</param>
        /// <returns>The simplified mapped <see cref="TodoTaskModel"/> API model.</returns>
        /// <exception cref="ArgumentNullException">Thrown if the <paramref name="todoTask"/> is null.</exception>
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

        /// <summary>
        /// Maps a <see cref="TodoTask"/> domain model to a <see cref="TodoTaskModel"/> API model,
        /// including TodoList details.
        /// </summary>
        /// <param name="todoTask">The <see cref="TodoTask"/> domain model to map.</param>
        /// <returns>The mapped <see cref="TodoTaskModel"/> API model, including TodoList details.</returns>
        /// <exception cref="ArgumentNullException">Thrown if the <paramref name="todoTask"/> is null.</exception>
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

        /// <summary>
        /// Maps a <see cref="TodoTaskModel"/> API model to a <see cref="TodoTask"/> domain model.
        /// </summary>
        /// <param name="todoTaskModel">The <see cref="TodoTaskModel"/> API model to map.</param>
        /// <returns>The mapped <see cref="TodoTask"/> domain model.</returns>
        /// <exception cref="ArgumentNullException">Thrown if the <paramref name="todoTaskModel"/> is null.</exception>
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

        /// <summary>
        /// Maps a <see cref="TodoTaskTag"/> domain model to a <see cref="TodoTaskTagModel"/> API model.
        /// </summary>
        /// <param name="todoTaskTag">The <see cref="TodoTaskTag"/> domain model to map.</param>
        /// <returns>The mapped <see cref="TodoTaskTagModel"/> API model.</returns>
        /// <exception cref="ArgumentNullException">Thrown if the <paramref name="todoTaskTag"/> is null.</exception>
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

        /// <summary>
        /// Maps a <see cref="TodoTaskTagModel"/> API model to a <see cref="TodoTaskTag"/> domain model.
        /// </summary>
        /// <param name="todoTaskTagModel">The <see cref="TodoTaskTagModel"/> API model to map.</param>
        /// <returns>The mapped <see cref="TodoTaskTag"/> domain model.</returns>
        /// <exception cref="ArgumentNullException">Thrown if the <paramref name="todoTaskTagModel"/> is null.</exception>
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

        /// <summary>
        /// Maps a <see cref="TodoTaskComment"/> domain model to a <see cref="TodoTaskCommentModel"/> API model.
        /// </summary>
        /// <param name="todoTaskComment">The <see cref="TodoTaskComment"/> domain model to map.</param>
        /// <returns>The mapped <see cref="TodoTaskCommentModel"/> API model.</returns>
        /// <exception cref="ArgumentNullException">Thrown if the <paramref name="todoTaskComment"/> is null.</exception>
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

        /// <summary>
        /// Maps a <see cref="TodoTaskCommentModel"/> API model to a <see cref="TodoTaskComment"/> domain model.
        /// </summary>
        /// <param name="todoTaskCommentModel">The <see cref="TodoTaskCommentModel"/> API model to map.</param>
        /// <returns>The mapped <see cref="TodoTaskComment"/> domain model.</returns>
        /// <exception cref="ArgumentNullException">Thrown if the <paramref name="todoTaskCommentModel"/> is null.</exception>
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
}

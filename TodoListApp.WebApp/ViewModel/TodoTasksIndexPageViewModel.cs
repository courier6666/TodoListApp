using TodoListApp.WebApi.Models;
using TodoListApp.WebApp.Models;

namespace TodoListApp.WebApp.ViewModel
{
    /// <summary>
    /// View model for displaying a paged list of to-do tasks on the index page, including optional search results and prompt.
    /// </summary>
    public class TodoTasksIndexPageViewModel
    {
        /// <summary>
        /// Gets or sets the collection of to-do tasks to be displayed on the page.
        /// </summary>
        public IEnumerable<TodoTaskModel> PagedTodoTasks { get; set; } = default!;

        /// <summary>
        /// Gets or sets the optional prompt to be displayed on the page.
        /// </summary>
        public string? Prompt { get; set; }

        /// <summary>
        /// Gets or sets the pagination information for the to-do tasks list.
        /// </summary>
        public PagingInfoModel PagingInfo { get; set; } = default!;

        /// <summary>
        /// Gets or sets the label for the search result, if applicable.
        /// </summary>
        public string? SearchResultLabel { get; set; }
    }
}

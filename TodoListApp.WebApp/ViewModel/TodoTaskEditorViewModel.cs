using TodoListApp.WebApi.Models;

namespace TodoListApp.WebApp.ViewModel
{
    /// <summary>
    /// View model for editing a to-do task, including task details, action types, and form settings.
    /// </summary>
    public class TodoTaskEditorViewModel
    {
        /// <summary>
        /// Gets or sets the to-do task details to be edited.
        /// </summary>
        public TodoTaskModel TodoTask { get; set; } = default!;

        /// <summary>
        /// Gets or sets the action type (e.g., create or edit) for the to-do task.
        /// </summary>
        public string Action { get; set; } = default!;

        /// <summary>
        /// Gets or sets the title of the page or form.
        /// </summary>
        public string Title { get; set; } = default!;

        /// <summary>
        /// Gets or sets the name of the button action (e.g., save or submit).
        /// </summary>
        public string ButtonActionName { get; set; } = default!;

        /// <summary>
        /// Gets or sets a value indicating whether all fields are readonly.
        /// </summary>
        public bool AllReadonly { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the task is created from the to-do list page.
        /// </summary>
        public bool IsCreatedFromTodoListPage { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the tags form should be included in the editor.
        /// </summary>
        public bool IncludeTagsForm { get; set; }
    }
}

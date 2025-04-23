using TodoListApp.WebApi.Models;

namespace TodoListApp.WebApp.ViewModel
{
    /// <summary>
    /// View model for editing a to-do task tag, including task ID, action type, and other metadata.
    /// </summary>
    public class TodoTaskTagEditorViewModel
    {
        /// <summary>
        /// Gets or sets the to-do task tag to be edited.
        /// </summary>
        public TodoTaskTagModel TodoTaskTag { get; set; } = default!;

        /// <summary>
        /// Gets or sets the action type for the task tag editor (e.g., create, update).
        /// </summary>
        public string Action { get; set; } = default!;

        /// <summary>
        /// Gets or sets the title to be displayed in the task tag editor.
        /// </summary>
        public string Title { get; set; } = default!;

        /// <summary>
        /// Gets or sets the name of the button action (e.g., save, cancel).
        /// </summary>
        public string ButtonActionName { get; set; } = default!;

        /// <summary>
        /// Gets or sets a value indicating whether all fields in the editor should be readonly.
        /// </summary>
        public bool AllReadonly { get; set; }

        /// <summary>
        /// Gets or sets the optional task ID associated with the task tag.
        /// </summary>
        public long? TaskId { get; set; } = default!;
    }
}

using TodoListApp.WebApi.Models;

namespace TodoListApp.WebApp.ViewModel
{
    /// <summary>
    /// View model for editing or displaying a to-do list with related metadata.
    /// </summary>
    public class TodoListEditorViewModel
    {
        /// <summary>
        /// Gets or sets the to-do list model being edited or displayed.
        /// </summary>
        public TodoListModel TodoList { get; set; } = default!;

        /// <summary>
        /// Gets or sets the action that is being performed (e.g., create, edit).
        /// </summary>
        public string Action { get; set; } = default!;

        /// <summary>
        /// Gets or sets the title displayed on the form or page.
        /// </summary>
        public string Title { get; set; } = default!;

        /// <summary>
        /// Gets or sets the name of the button action (e.g., Save, Update).
        /// </summary>
        public string ButtonActionName { get; set; } = default!;

        /// <summary>
        /// Gets or sets a value indicating whether all fields are read-only.
        /// </summary>
        public bool AllReadonly { get; set; }
    }
}

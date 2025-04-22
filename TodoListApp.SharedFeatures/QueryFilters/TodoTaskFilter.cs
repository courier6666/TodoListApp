using TodoListApp.SharedFeatures.Enums;

namespace TodoListApp.SharedFeatures.QueryFilters
{
    /// <summary>
    /// Represents the filter criteria for querying to-do tasks.
    /// </summary>
    public class TodoTaskFilter
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="TodoTaskFilter"/> class.
        /// </summary>
        public TodoTaskFilter()
        {
        }

        /// <summary>
        /// Gets or sets the maximum creation date for the tasks to filter by.
        /// </summary>
        public DateTime? MaxCreateDate { get; set; }

        /// <summary>
        /// Gets or sets the minimum creation date for the tasks to filter by.
        /// </summary>
        public DateTime? MinCreateDate { get; set; }

        /// <summary>
        /// Gets or sets the maximum due date for the tasks to filter by.
        /// </summary>
        public DateTime? MaxDueDate { get; set; }

        /// <summary>
        /// Gets or sets the minimum due date for the tasks to filter by.
        /// </summary>
        public DateTime? MinDueDate { get; set; }

        /// <summary>
        /// Gets or sets the status of the tasks to filter by.
        /// </summary>
        public string? Status { get; set; }

        /// <summary>
        /// Gets or sets the field to order the tasks by.
        /// </summary>
        public TodoTaskFilterOrderBy? OrderBy { get; set; }

        /// <summary>
        /// Gets or sets the direction of sorting (ascending or descending).
        /// </summary>
        public SortDirection? SortDirection { get; set; }
    }
}

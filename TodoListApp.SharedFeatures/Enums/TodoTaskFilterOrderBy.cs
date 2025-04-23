using System.Runtime.Serialization;

namespace TodoListApp.SharedFeatures.Enums
{
    /// <summary>
    /// Represents the different criteria for ordering to-do tasks in filters.
    /// </summary>
    public enum TodoTaskFilterOrderBy
    {
        /// <summary>
        /// Sort tasks by their status.
        /// </summary>
        [EnumMember(Value = "Status")]
        Status,

        /// <summary>
        /// Sort tasks by their creation date.
        /// </summary>
        [EnumMember(Value = "CreatedDate")]
        CreatedDate,

        /// <summary>
        /// Sort tasks by their due date.
        /// </summary>
        [EnumMember(Value = "DueDate")]
        DueDate,
    }
}

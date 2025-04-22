using System.Runtime.Serialization;

namespace TodoListApp.WebApi.Services.Models.Enums
{
    /// <summary>
    /// Represents the result of a modification operation on task tags.
    /// </summary>
    public enum ModifyTodoTaskTagsResult
    {
        /// <summary>
        /// Indicates that the operation was successful.
        /// </summary>
        [EnumMember(Value = "Success")]
        Success,

        /// <summary>
        /// Indicates that the specified task could not be found.
        /// </summary>
        [EnumMember(Value = "TaskNotFound")]
        TaskNotFound,

        /// <summary>
        /// Indicates that the specified tag could not be found.
        /// </summary>
        [EnumMember(Value = "TagNotFound")]
        TagNotFound,

        /// <summary>
        /// Indicates that the specified tag was not found in the task.
        /// </summary>
        [EnumMember(Value = "ExistingTagInTaskNotFound")]
        ExistingTagInTaskNotFound,
    }
}

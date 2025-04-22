using System.Runtime.Serialization;

namespace TodoListApp.WebApi.Services.Models.Enums
{
    /// <summary>
    /// Represents the result of a task status change operation.
    /// </summary>
    public enum ChangeTaskStatusResult
    {
        /// <summary>
        /// Indicates that the task status change was successful.
        /// </summary>
        [EnumMember(Value = "Success")]
        Success,

        /// <summary>
        /// Indicates that the task could not be found.
        /// </summary>
        [EnumMember(Value = "TaskNotFound")]
        TaskNotFound,

        /// <summary>
        /// Indicates that the specified status could not be found.
        /// </summary>
        [EnumMember(Value = "StatusNotFound")]
        StatusNotFound,

        /// <summary>
        /// Indicates that the assignee for the task could not be found.
        /// </summary>
        [EnumMember(Value = "AssigneeNotFound")]
        AssigneeNotFound,
    }
}

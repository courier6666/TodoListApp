using System.Runtime.Serialization;

namespace TodoListApp.SharedFeatures.Enums
{
    /// <summary>
    /// Represents the status of a task.
    /// </summary>
    public enum TaskStatusId
    {
        /// <summary>
        /// Indicates that the task has no status.
        /// </summary>
        [EnumMember(Value = "None")]
        None = 0,

        /// <summary>
        /// Indicates that the task has not started.
        /// </summary>
        [EnumMember(Value = "NotStarted")]
        NotStarted = 1,

        /// <summary>
        /// Indicates that the task is currently in progress.
        /// </summary>
        [EnumMember(Value = "InProgress")]
        InProgress = 2,

        /// <summary>
        /// Indicates that the task has been completed.
        /// </summary>
        [EnumMember(Value = "Completed")]
        Completed = 3,
    }
}

using System.Runtime.Serialization;

namespace TodoListApp.SharedFeatures.Enums
{
    public enum TaskStatusId
    {
        [EnumMember(Value = "None")]
        None = 0,

        [EnumMember(Value = "NotStarted")]
        NotStarted = 1,

        [EnumMember(Value = "InProgress")]
        InProgress = 2,

        [EnumMember(Value = "Completed")]
        Completed = 3,
    }
}

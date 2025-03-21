using System.Runtime.Serialization;

namespace TodoListApp.WebApi.Services.Models.Enums;
public enum ChangeTaskStatusResult
{
    [EnumMember(Value = "Success")]
    Success,

    [EnumMember(Value = "TaskNotFound")]
    TaskNotFound,

    [EnumMember(Value = "StatusNotFound")]
    StatusNotFound,

    [EnumMember(Value = "AssigneeNotFound")]
    AssigneeNotFound,
}

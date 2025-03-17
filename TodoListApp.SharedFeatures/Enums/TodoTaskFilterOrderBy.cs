using System.Runtime.Serialization;

namespace TodoListApp.SharedFeatures.Enums;
public enum TodoTaskFilterOrderBy
{
    [EnumMember(Value = "Status")]
    Status,

    [EnumMember(Value = "CreatedDate")]

    CreatedDate,

    [EnumMember(Value = "DueDate")]
    DueDate,
}

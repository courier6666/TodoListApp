using System.Runtime.Serialization;

namespace TodoListApp.SharedFeatures.Enums;
public enum SortDirection
{
    [EnumMember(Value = "Ascending")]
    Ascending,

    [EnumMember(Value = "Descending")]
    Descending,
}

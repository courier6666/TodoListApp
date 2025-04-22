using System.Runtime.Serialization;

namespace TodoListApp.SharedFeatures.Enums;

/// <summary>
/// Represents the sort direction for ordering results.
/// </summary>
public enum SortDirection
{
    /// <summary>
    /// Represents ascending order for sorting.
    /// </summary>
    [EnumMember(Value = "Ascending")]
    Ascending,

    /// <summary>
    /// Represents descending order for sorting.
    /// </summary>
    [EnumMember(Value = "Descending")]
    Descending,
}

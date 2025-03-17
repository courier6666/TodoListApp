using TodoListApp.SharedFeatures.Enums;

namespace TodoListApp.SharedFeatures.QueryFilters;

public class TodoTaskFilter
{
    public TodoTaskFilter()
    {

    }

    public DateTime? MaxCreateDate { get; set; } = default!;

    public DateTime? MinCreateDate { get; set; } = default!;

    public DateTime? MaxDueDate { get; set; } = default!;

    public DateTime? MinDueDate { get; set; } = default!;

    public string? Status { get; set; } = default!;

    public TodoTaskFilterOrderBy? OrderBy { get; set; } = default!;

    public SortDirection? SortDirection { get; set; }
}

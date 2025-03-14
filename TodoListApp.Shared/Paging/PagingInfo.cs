using System.Text.Json.Serialization;

namespace TodoListApp.Shared.Paging;

public class PagingInfo<TModel>
    where TModel : class
{
    public PagingInfo(IEnumerable<TModel> pagedItems, int totalCount, int page, int pageLength)
    {
        this.Items = pagedItems;
        this.TotalCount = totalCount;
        this.Page = page;
        this.PageLength = pageLength;
        this.Pages = (int)Math.Ceiling((float)this.TotalCount / this.PageLength);
    }

    public PagingInfo()
    {

    }

    public IEnumerable<TModel> Items { get; init; } = default!;

    public int Page { get; init; } = default!;

    public int PageLength { get; init; } = default!;

    public int TotalCount { get; init; } = default!;

    public int Pages { get; init; } = default!;

    [JsonIgnore]
    public bool HasPreviousPage => this.Page > 1;

    [JsonIgnore]
    public bool HasNextPage => this.Page < this.Pages;
}

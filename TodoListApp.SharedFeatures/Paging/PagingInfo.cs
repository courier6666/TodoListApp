using System.Collections;
using System.Text.Json.Serialization;

namespace TodoListApp.SharedFeatures.Paging;

public class PagingInfo<TModel>
    where TModel : class
{
    public PagingInfo(IEnumerable<TModel> pagedItems, int totalCount, int page, int pageLength)
    {
        this.Items = pagedItems.ToList();
        this.TotalCount = totalCount;
        this.Page = page;
        this.PageLength = pageLength;
        this.Pages = (int)Math.Ceiling((float)this.TotalCount / this.PageLength);
    }

    public PagingInfo()
    {

    }

    public List<TModel> Items { get; set; } = new();

    public int Page { get; set; } = default!;

    public int PageLength { get; set; } = default!;

    public int TotalCount { get; set; } = default!;

    public int Pages { get; set; } = default!;

    [JsonIgnore]
    public bool HasPreviousPage => this.Page > 1;

    [JsonIgnore]
    public bool HasNextPage => this.Page < this.Pages;
}

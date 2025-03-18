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

    /// <summary>
    /// Never use this construсtor for initialization! This constructor only used for json serialization!
    /// </summary>
    public PagingInfo()
    {

    }

    public ICollection<TModel> Items { get; set; }

    public int Page { get; set; }

    public int PageLength { get; set; }

    public int TotalCount { get; set; }

    public int Pages { get; set; }

    public bool HasPreviousPage => this.Page > 1;

    public bool HasNextPage => this.Page < this.Pages;
}

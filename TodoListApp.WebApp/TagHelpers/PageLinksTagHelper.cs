using System.Globalization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc.Routing;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.AspNetCore.Razor.TagHelpers;
using TodoListApp.WebApp.Models;

namespace TodoListApp.WebApp.TagHelpers;

/// <summary>
/// Tag helper that generates pagination links for a page model.
/// </summary>
[HtmlTargetElement("div", Attributes = "page-model", TagStructure = TagStructure.NormalOrSelfClosing)]
public class PageLinksTagHelper : TagHelper
{
    private readonly IUrlHelperFactory urlHelperFactory;

    /// <summary>
    /// Initializes a new instance of the <see cref="PageLinksTagHelper"/> class.
    /// </summary>
    /// <param name="urlHelperFactory">The URL helper factory.</param>
    public PageLinksTagHelper(IUrlHelperFactory urlHelperFactory)
    {
        this.urlHelperFactory = urlHelperFactory;
    }

    /// <summary>
    /// Gets or sets the route name for the page links.
    /// </summary>
    public string? PageRoute { get; set; }

    /// <summary>
    /// Gets the additional values to include in the generated URLs.
    /// </summary>
    [HtmlAttributeName(DictionaryAttributePrefix = "page-url-")]
    public Dictionary<string, object> PageUrlValues { get; } = new Dictionary<string, object>();

    /// <summary>
    /// Gets or sets the current view context.
    /// </summary>
    [ViewContext]
    [HtmlAttributeNotBound]
    public ViewContext? ViewContext { get; set; } = default!;

    /// <summary>
    /// Gets or sets the paging information model.
    /// </summary>
    public PagingInfoModel? PageModel { get; set; } = default!;

    /// <summary>
    /// Gets or sets the CSS class for the left arrow link.
    /// </summary>
    public string PageLeftClass { get; set; } = default!;

    /// <summary>
    /// Gets or sets the CSS class for the right arrow link.
    /// </summary>
    public string PageRightClass { get; set; } = default!;

    /// <summary>
    /// Gets or sets the CSS class for the selected page.
    /// </summary>
    public string PageSelectedClass { get; set; } = default!;

    /// <summary>
    /// Gets or sets the CSS class for general page links.
    /// </summary>
    public string PageClass { get; set; } = default!;

    /// <summary>
    /// Gets or sets the icon class for the left navigation symbol.
    /// </summary>
    public string PageLeftSymbol { get; set; } = default!;

    /// <summary>
    /// Gets or sets the icon class for the right navigation symbol.
    /// </summary>
    public string PageRightSymbol { get; set; } = default!;

    /// <summary>
    /// Gets or sets the action name to use when generating page links.
    /// </summary>
    public string? PageAction { get; set; } = default!;

    /// <summary>
    /// Gets or sets the CSS class used for page arrow links.
    /// </summary>
    public string PageArrowClass { get; set; } = default!;

    /// <summary>
    /// Gets or sets the string used to separate intervals in the pagination.
    /// </summary>
    public string IntervalSeparator { get; set; } = "...";

    /// <summary>
    /// Gets or sets the number of pages shown before and after the selected page.
    /// </summary>
    public int NumberOfPagesFromSelectedPageVisible { get; set; } = 1;

    /// <summary>
    /// Processes the tag helper and generates pagination HTML.
    /// </summary>
    /// <param name="context">The tag helper context.</param>
    /// <param name="output">The tag helper output.</param>
    public override void Process(TagHelperContext context, TagHelperOutput output)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(output);

        if (this.ViewContext != null && this.PageModel != null)
        {
            TagBuilder result = new TagBuilder("div");

            TagBuilder pageLinkLeft = new TagBuilder("a");
            if (this.PageModel.HasPreviousPage)
            {
                pageLinkLeft.Attributes["href"] = this.GetHrefAttributeForPageLink(this.PageModel.Page - 1);
            }

            pageLinkLeft.AddCssClass(this.PageArrowClass);
            pageLinkLeft.AddCssClass(this.PageLeftClass);
            TagBuilder pageLinkLeftImage = new TagBuilder("i");
            pageLinkLeftImage.AddCssClass(this.PageLeftSymbol);
            _ = pageLinkLeft.InnerHtml.AppendHtml(pageLinkLeftImage);

            TagBuilder pageLinkRight = new TagBuilder("a");
            if (this.PageModel.HasNextPage)
            {
                pageLinkRight.Attributes["href"] = this.GetHrefAttributeForPageLink(this.PageModel.Page + 1);
            }

            pageLinkRight.AddCssClass(this.PageArrowClass);
            pageLinkRight.AddCssClass(this.PageRightClass);
            TagBuilder pageLinkRightImage = new TagBuilder("i");
            pageLinkRightImage.AddCssClass(this.PageRightSymbol);
            _ = pageLinkRight.InnerHtml.AppendHtml(pageLinkRightImage);

            _ = result.InnerHtml.AppendHtml(pageLinkLeft);

            TagBuilder pagesLinks = new TagBuilder("div");
            var visiblePagesLinks = new List<int>();

            int begin = Math.Max(1, this.PageModel.Page - this.NumberOfPagesFromSelectedPageVisible);
            int end = Math.Min(this.PageModel.TotalPages, this.PageModel.Page + this.NumberOfPagesFromSelectedPageVisible);
            for (int i = begin; i <= end; ++i)
            {
                visiblePagesLinks.Add(i);
            }

            if (visiblePagesLinks[0] != 1)
            {
                visiblePagesLinks.Insert(0, 1);
            }

            if (visiblePagesLinks[visiblePagesLinks.Count - 1] != this.PageModel.TotalPages)
            {
                visiblePagesLinks.Add(this.PageModel.TotalPages);
            }

            for (int i = 0; i < visiblePagesLinks.Count - 1; ++i)
            {
                TagBuilder pageLink = new TagBuilder("a");
                pageLink.AddCssClass(visiblePagesLinks[i] == this.PageModel.Page ? this.PageSelectedClass : this.PageClass);
                _ = pageLink.InnerHtml.AppendHtml(visiblePagesLinks[i] == this.PageModel.Page ? $"<b>{visiblePagesLinks[i]}</b>" : visiblePagesLinks[i].ToString(CultureInfo.InvariantCulture));
                _ = pageLink.Attributes["href"] = this.GetHrefAttributeForPageLink(visiblePagesLinks[i]);
                _ = pagesLinks.InnerHtml.AppendHtml(pageLink);
                if (visiblePagesLinks[i + 1] - visiblePagesLinks[i] > 1)
                {
                    TagBuilder separator = new TagBuilder("span");
                    _ = separator.InnerHtml.AppendHtml(this.IntervalSeparator);
                    _ = pagesLinks.InnerHtml.AppendHtml(separator);
                }
            }

            TagBuilder endPageLink = new TagBuilder("a");
            endPageLink.AddCssClass(visiblePagesLinks[visiblePagesLinks.Count - 1] == this.PageModel.Page ? this.PageSelectedClass : this.PageClass);
            _ = endPageLink.InnerHtml.AppendHtml(visiblePagesLinks[visiblePagesLinks.Count - 1] == this.PageModel.Page ? $"<b>{visiblePagesLinks[visiblePagesLinks.Count - 1]}</b>" : visiblePagesLinks[visiblePagesLinks.Count - 1].ToString(CultureInfo.InvariantCulture));
            endPageLink.Attributes["href"] = this.GetHrefAttributeForPageLink(visiblePagesLinks[visiblePagesLinks.Count - 1]);
            _ = pagesLinks.InnerHtml.AppendHtml(endPageLink);

            _ = result.InnerHtml.AppendHtml(pagesLinks);

            _ = result.InnerHtml.AppendHtml(pageLinkRight);

            _ = output.Content.AppendHtml(result.InnerHtml);
        }
    }

    /// <summary>
    /// Generates the URL for a given page number.
    /// </summary>
    /// <param name="page">The page number to link to.</param>
    /// <returns>The generated URL string.</returns>
    private string GetHrefAttributeForPageLink(int page)
    {
        if (this.ViewContext == null)
        {
            return string.Empty;
        }

        IUrlHelper urlHelper = this.urlHelperFactory.GetUrlHelper(this.ViewContext);
        var queryParams = this.ViewContext.HttpContext.Request.Query.
            ToDictionary(q => q.Key, q => q.Value);

        queryParams["page"] = page.ToString(CultureInfo.InvariantCulture);

        return (this.PageAction is not null ?
                urlHelper.Action(action: this.PageAction, values: this.PageUrlValues) :
                urlHelper.RouteUrl(routeName: this.PageRoute, values: this.PageUrlValues)) + QueryString.Create(queryParams);
    }
}

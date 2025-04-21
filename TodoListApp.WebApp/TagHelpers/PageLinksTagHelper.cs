using System.Globalization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc.Routing;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.AspNetCore.Razor.TagHelpers;
using TodoListApp.WebApp.Models;

namespace TodoListApp.WebApp.TagHelpers;

// You may need to install the Microsoft.AspNetCore.Razor.Runtime package into your project
[HtmlTargetElement("div", Attributes = "page-model", TagStructure = TagStructure.NormalOrSelfClosing)]
public class PageLinksTagHelper : TagHelper
{
    private readonly IUrlHelperFactory urlHelperFactory;

    public PageLinksTagHelper(IUrlHelperFactory urlHelperFactory)
    {
        this.urlHelperFactory = urlHelperFactory;
    }

    public string? PageRoute { get; set; }

    [HtmlAttributeName(DictionaryAttributePrefix = "page-url-")]
    public Dictionary<string, object> PageUrlValues { get; set; } = new Dictionary<string, object>();

    [ViewContext]
    [HtmlAttributeNotBound]
    public ViewContext? ViewContext { get; set; } = default!;

    public PagingInfoModel? PageModel { get; set; } = default!;

    public string PageLeftClass { get; set; } = default!;

    public string PageRightClass { get; set; } = default!;

    public string PageSelectedClass { get; set; } = default!;

    public string PageClass { get; set; } = default!;

    public string PageLeftSymbol { get; set; } = default!;

    public string PageRightSymbol { get; set; } = default!;

    public string? PageAction { get; set; } = default!;

    public string PageArrowClass { get; set; } = default!;

    public string IntervalSeparator { get; set; } = "...";

    // length from selected page that would form an interval, one means  - "1...5 6 7...9", where six is selected page, two means - "1...5 6 7 8 9...11", where seven is selected page
    public int NumberOfPagesFromSelectedPageVisible { get; set; } = 1;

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

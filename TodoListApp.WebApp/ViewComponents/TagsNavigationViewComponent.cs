using Microsoft.AspNetCore.Mvc;
using TodoListApp.WebApp.MappingExtension;
using TodoListApp.WebApp.Models;
using TodoListApp.WebApp.Services.Interfaces;
using TodoListApp.WebApp.ViewModel;

namespace TodoListApp.WebApp.ViewComponents;

public class TagsNavigationViewComponent : ViewComponent
{
    private readonly ITodoTaskTagWebApiService todoTaskTagWebApiService;

    public TagsNavigationViewComponent(ITodoTaskTagWebApiService todoTaskTagWebApiService)
    {
        this.todoTaskTagWebApiService = todoTaskTagWebApiService;
    }

    public async Task<IViewComponentResult> InvokeAsync()
    {
        var pagedTags = await this.todoTaskTagWebApiService.GetAtPageAsync(1, 15);

        if (pagedTags.Failed)
        {
            return this.View(new TagsNavigationViewModel()
            {
                Loaded = false,
            });
        }

        return this.View(new TagsNavigationViewModel()
        {
            Loaded = true,
            PagingInfo = new PagingInfoModel()
            {
                PageSize = pagedTags.Value!.PageLength,
                HasNextPage = pagedTags.Value!.HasNextPage,
                HasPreviousPage = pagedTags.Value!.HasPreviousPage,
                Page = pagedTags.Value!.Page,
                TotalCount = pagedTags.Value!.TotalCount,
                TotalPages = pagedTags.Value!.Pages,
            },
            Tags = pagedTags.Value!.Items.Select(t => t.MapToTodoTaskTagModel()),
        });
    }
}

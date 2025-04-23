using Microsoft.AspNetCore.Mvc;
using TodoListApp.WebApp.MappingExtension;
using TodoListApp.WebApp.Models;
using TodoListApp.WebApp.Services.Interfaces;
using TodoListApp.WebApp.ViewModel;

namespace TodoListApp.WebApp.ViewComponents
{
    /// <summary>
    /// ViewComponent responsible for rendering tags navigation in the view.
    /// </summary>
    public class TagsNavigationViewComponent : ViewComponent
    {
        private readonly ITodoTaskTagWebApiService todoTaskTagWebApiService;

        /// <summary>
        /// Initializes a new instance of the <see cref="TagsNavigationViewComponent"/> class.
        /// </summary>
        /// <param name="todoTaskTagWebApiService">The service for interacting with to-do task tags via the Web API.</param>
        public TagsNavigationViewComponent(ITodoTaskTagWebApiService todoTaskTagWebApiService)
        {
            this.todoTaskTagWebApiService = todoTaskTagWebApiService;
        }

        /// <summary>
        /// Invokes the view component asynchronously to fetch and display the list of tags.
        /// </summary>
        /// <returns>A view component result with tags and pagination information.</returns>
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
}

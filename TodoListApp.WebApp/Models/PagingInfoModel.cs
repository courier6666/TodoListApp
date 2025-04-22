namespace TodoListApp.WebApp.Models
{
    /// <summary>
    /// Represents the pagination information for a list of items.
    /// </summary>
    public class PagingInfoModel
    {
        /// <summary>
        /// Gets or sets the number of items to display per page.
        /// </summary>
        public int PageSize { get; set; }

        /// <summary>
        /// Gets or sets the current page number.
        /// </summary>
        public int Page { get; set; }

        /// <summary>
        /// Gets or sets the total number of items available.
        /// </summary>
        public int TotalCount { get; set; }

        /// <summary>
        /// Gets or sets the total number of pages available based on the total item count and page size.
        /// </summary>
        public int TotalPages { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether there is a next page of results.
        /// </summary>
        public bool HasNextPage { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether there is a previous page of results.
        /// </summary>
        public bool HasPreviousPage { get; set; }
    }
}

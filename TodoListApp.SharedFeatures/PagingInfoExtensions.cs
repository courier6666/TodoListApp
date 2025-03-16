using TodoListApp.SharedFeatures.Paging;

namespace TodoListApp.SharedFeatures
{
    public static class PagingInfoExtensions
    {
        public static PagingInfo<TModelTo> MapTo<TModelFrom, TModelTo>(this PagingInfo<TModelFrom> pagingInfo, Func<TModelFrom, TModelTo> selector)
            where TModelFrom : class
            where TModelTo : class
        {
            ArgumentNullException.ThrowIfNull(pagingInfo);
            ArgumentNullException.ThrowIfNull(selector);

            return new PagingInfo<TModelTo>(pagingInfo.Items.Select(selector), pagingInfo.TotalCount, pagingInfo.Page, pagingInfo.PageLength);
        }
    }
}

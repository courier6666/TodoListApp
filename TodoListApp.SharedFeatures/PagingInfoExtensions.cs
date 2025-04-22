using TodoListApp.SharedFeatures.Paging;

namespace TodoListApp.SharedFeatures
{
    public static class PagingInfoExtensions
    {
        /// <summary>
        /// Maps the items of the current PagingInfo to a new type using the provided selector function.
        /// </summary>
        /// <typeparam name="TModelFrom">The type of the current items in the PagingInfo.</typeparam>
        /// <typeparam name="TModelTo">The type to which the items will be mapped.</typeparam>
        /// <param name="pagingInfo">The PagingInfo instance to be transformed.</param>
        /// <param name="selector">A function that maps items from <typeparamref name="TModelFrom"/> to <typeparamref name="TModelTo"/>.</param>
        /// <returns>A new PagingInfo instance containing the transformed items.</returns>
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

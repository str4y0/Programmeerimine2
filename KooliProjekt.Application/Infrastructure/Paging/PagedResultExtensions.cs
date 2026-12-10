using System;
using System.Linq;

namespace KooliProjekt.Application.Infrastructure.Paging
{
    public static class PagedResultExtensions
    {
        // Teisendab lehekülje sisu (nt entity => DTO), säilitades lehekülje andmed
        public static PagedResult<TResult> Map<TSource, TResult>(
            this PagedResult<TSource> source,
            Func<TSource, TResult> selector)
        {
            return new PagedResult<TResult>
            {
                CurrentPage = source.CurrentPage,
                PageSize = source.PageSize,
                PageCount = source.PageCount,
                RowCount = source.RowCount,
                Results = source.Results.Select(selector).ToList()
            };
        }
    }
}

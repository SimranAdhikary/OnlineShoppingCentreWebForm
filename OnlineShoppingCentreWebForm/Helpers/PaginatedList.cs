using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;
using System.Web;

namespace OnlineShoppingCentreWebForm.Helpers
{
    public class PaginatedList<T> : List<T>
    {
        public int PageIndex { get; private set; }
        public int TotalPages { get; private set; }
        public int TotalCount { get; private set; }
        public int PageSize { get; private set; }

        public bool HasPreviousPage => PageIndex > 1;
        public bool HasNextPage => PageIndex < TotalPages;

        public PaginatedList(
            List<T> items,
            int count,
            int pageIndex,
            int pageSize)
        {
            PageIndex = pageIndex;
            PageSize = pageSize;
            TotalCount = count;

            TotalPages = (int)Math.Ceiling(
                count / (double)pageSize
            );

            AddRange(items);
        }

        public static PaginatedList<T> Create(
            IQueryable<T> source,
            int pageIndex,
            int pageSize)
        {
            int count = source.Count();

            var items = source
                .Skip((pageIndex - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            return new PaginatedList<T>(
                items,
                count,
                pageIndex,
                pageSize
            );
        }

        // Asynchronous pagination for EF6

        public static async Task<PaginatedList<T>> CreateAsync(
            IQueryable<T> source,
            int pageIndex,
            int pageSize)
        {
            if (pageIndex < 1)
                pageIndex = 1;

            if (pageSize < 1)
                throw new ArgumentOutOfRangeException("pageSize");

            int count = await source.CountAsync();

            int totalPages = (int)Math.Ceiling(
                count / (double)pageSize
            );

            if (totalPages > 0 && pageIndex > totalPages)
                pageIndex = totalPages;

            var items = await source
                .Skip((pageIndex - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return new PaginatedList<T>(
                items,
                count,
                pageIndex,
                pageSize
            );
        }
    }
}
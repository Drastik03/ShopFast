using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShopFast.Persistence.Utils
{
    public static class IQueryableExtension
    {
        public static IQueryable<T> Pagination<T>(this IQueryable<T> query, int pageNumber, int pageSize)
        {
            return query
                .Skip(pageSize * (pageNumber - 1))
                .Take(pageSize);
        }
    }
}

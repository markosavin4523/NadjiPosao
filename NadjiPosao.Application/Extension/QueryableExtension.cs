using NadjiPosao.Application.DTO.Response;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;

namespace NadjiPosao.Application.Extension
{
    public static class QueryableExtensions
    {
        public static PagedResponse<TDto> Paginate<TEntity, TDto>(this IQueryable<TEntity> query, PagedSearch search, Expression<Func<TEntity, TDto>> transform)
            where TDto : class
        {
            if (search.PerPage <= 5)
            {
                search.PerPage = 10;
            }

            if (search.Page < 1)
            {
                search.Page = 1;
            }

            var skip = (search.Page - 1) * search.PerPage;

            var totalCount = query.Count();

            query = query.Skip(skip.Value).Take(search.PerPage.Value);

            return new PagedResponse<TDto>
            {
                PerPage = search.PerPage.Value,
                CurrentPage = search.Page.Value,
                Items = query.Select(transform),
                TotalCount = totalCount
            };
        }
    }
}

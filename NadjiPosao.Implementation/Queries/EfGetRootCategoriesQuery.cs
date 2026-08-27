using NadjiPosao.Application.DTO.Response;
using NadjiPosao.Application.Queries;
using NadjiPosao.DataAcess;
using NadjiPosao.Domain;
using NadjiPosao.Implementation.Attributes;
using System;
using System.Collections.Generic;
using System.Text;

namespace NadjiPosao.Implementation.Queries
{
    [AllowForRole(2)]
    [AllowForRole(3)]
    public class EfGetRootCategoriesQuery : EfUseCase, IGetRootCategoriesQuery
    {
        public EfGetRootCategoriesQuery(NadjiPosaoDbContext ctx) : base(ctx)
        {
        }

        public string Name => "get root categories";

        public string Id => "21";

        public IEnumerable<CategoryDto> Execute(object request)
        {
            IQueryable<Category> query = _ctx.Categories.Where(x => x.ParentId == null);

            return query.Select(x => new CategoryDto
            {
                Name = x.Name,
                Id = x.Id,
                ParentId = x.ParentId
            }).ToList();
        }
    }
}

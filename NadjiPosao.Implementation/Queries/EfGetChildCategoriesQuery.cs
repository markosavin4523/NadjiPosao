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
    public class EfGetChildCategoriesQuery : EfUseCase, IGetChildCategoriesQuery
    {
        public EfGetChildCategoriesQuery(NadjiPosaoDbContext ctx) : base(ctx)
        {
        }

        public string Name => "get child categories";

        public string Id => "22";

        public IEnumerable<CategoryDto> Execute(int request)
        {
            IQueryable<Category> query = _ctx.Categories.Where(x => x.ParentId == request);

            return query.Select(x => new CategoryDto
            {
                Id = x.Id,
                Name = x.Name,
                ParentId = x.ParentId
            }).ToList();
        }
    }
}

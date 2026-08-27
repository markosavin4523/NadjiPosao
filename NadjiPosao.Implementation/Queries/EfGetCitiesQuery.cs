using NadjiPosao.Application.DTO.Response;
using NadjiPosao.Application.DTO.Search;
using NadjiPosao.Application.Queries;
using NadjiPosao.DataAcess;
using NadjiPosao.Domain;
using NadjiPosao.Implementation.Attributes;
using System;
using System.Collections.Generic;
using System.Text;

namespace NadjiPosao.Implementation.Queries
{
    public class EfGetCitiesQuery : EfUseCase, IGetCitiesQuery
    {
        public EfGetCitiesQuery(NadjiPosaoDbContext ctx) : base(ctx)
        {
        }

        public string Name => "Search cities";

        public string Id => "1";

        public IEnumerable<CityDto> Execute(CitySearch request)
        {
            IQueryable<City> query = _ctx.Cities;
            if (!string.IsNullOrEmpty(request.Keyword))
            {
                query = query.Where(x => x.Name.Contains(request.Keyword));
            }
            var data = query.Select(x => new CityDto
            {
                Id = x.Id,
                Name = x.Name
            }).ToList();

            return data;
        }
    }
}

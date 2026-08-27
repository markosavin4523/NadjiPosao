using NadjiPosao.Application;
using NadjiPosao.Application.DTO.Response;
using NadjiPosao.Application.Extension;
using NadjiPosao.Application.Queries.CompanyQueries;
using NadjiPosao.DataAcess;
using NadjiPosao.Domain;
using NadjiPosao.Implementation.Attributes;
using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;

namespace NadjiPosao.Implementation.Queries.CompanyQueries
{
    [AllowForRole(2)]
    //kompanija gleda svoje oglase koje je postavila
    public class EfGetMyJobPositionsQuery : EfUseCase, IGetMyJobPositionsQuery
    {
        IApplicationUser _actor;
        public EfGetMyJobPositionsQuery(NadjiPosaoDbContext ctx, IApplicationUser actor) : base(ctx)
        {
            _actor = actor;
        }

        public string Name => "My positions";

        public string Id => "17";

        public PagedResponse<JobPositionDto> Execute(PagedSearch request)
        {
            IQueryable<JobPosition> query = _ctx.JobPositions.Where(x => x.UserId == _actor.Id).OrderBy(x => x.CreatedAt).OrderDescending();

            return query.Paginate(request, x => new JobPositionDto
            {
                Id = x.Id,
                Title = x.Title,
                CompanyName = x.User.CompanyInfo.Name ?? "",
                Category = x.Category.Name,
                Deadline = x.Deadline,
                SalaryFrom = x.SalaryFrom,
                SalaryTo = x.SalaryTo,
                CreatedAt = x.CreatedAt,
                IsActive = x.IsActive,
                IsLiked = x.SavedPositions.Any(sp => sp.UserId == _actor.Id)
            });

        }
    }
}

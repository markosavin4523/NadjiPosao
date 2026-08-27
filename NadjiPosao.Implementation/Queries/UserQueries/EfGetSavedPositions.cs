using Microsoft.Identity.Client;
using NadjiPosao.Application;
using NadjiPosao.Application.DTO.Response;
using NadjiPosao.Application.Extension;
using NadjiPosao.Application.Queries.UserQueries;
using NadjiPosao.DataAcess;
using NadjiPosao.Domain;
using NadjiPosao.Implementation.Attributes;
using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;

namespace NadjiPosao.Implementation.Queries.UserQueries
{
    [AllowForRole(3)]
    public class EfGetSavedPositions : EfUseCase, IGetSavedPositions
    {
        IApplicationUser _user;
        public EfGetSavedPositions(NadjiPosaoDbContext ctx, IApplicationUser user) : base(ctx)
        {
            _user = user;
        }

        public string Name => "My saves list";

        public string Id => "14";

        public PagedResponse<JobPositionDto> Execute(PagedSearch request)
        {
            IQueryable<JobPosition> query = _ctx.JobPositions.Where(x => x.SavedPositions.Any(sp => sp.UserId == _user.Id));

            return query.Paginate(request, x => new JobPositionDto
            {
                Id = x.Id,
                Title = x.Title,
                CompanyName = x.User.CompanyInfo.Name ?? "",
                Category = x.Category.Name,
                Deadline = x.Deadline,
                SalaryFrom = x.SalaryFrom,
                City = x.User.CompanyInfo.City.Name ?? "",
                SalaryTo = x.SalaryTo,
                CreatedAt = x.CreatedAt,
                IsActive = x.IsActive,
                IsLiked = x.SavedPositions.Any(sp => sp.UserId == _user.Id)
            });
        }
    }
}

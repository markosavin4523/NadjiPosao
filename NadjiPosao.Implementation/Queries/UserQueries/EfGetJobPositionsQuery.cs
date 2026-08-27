using NadjiPosao.Application;
using NadjiPosao.Application.DTO.Response;
using NadjiPosao.Application.DTO.Search;
using NadjiPosao.Application.Extension;
using NadjiPosao.Application.Queries.UserQueries;
using NadjiPosao.DataAcess;
using NadjiPosao.Domain;
using NadjiPosao.Implementation.Attributes;
using System;
using System.Collections.Generic;
using System.Text;

namespace NadjiPosao.Implementation.Queries.UserQueries
{
    [AllowForRole(3)]
    public class EfGetJobPositionsQuery : EfUseCase, IGetJobPositionsQuery
    {
        IApplicationUser actor;
        public EfGetJobPositionsQuery(NadjiPosaoDbContext ctx, IApplicationUser actor) : base(ctx)
        {
            this.actor = actor;
        }

        public string Name => "Search job positions";

        public string Id => "4";

        public PagedResponse<JobPositionDto> Execute(JobPositionSearch request)
        {
            IQueryable<JobPosition> query = _ctx.JobPositions.Where(x => x.IsActive && x.Deadline > DateTime.UtcNow);

            if (!string.IsNullOrEmpty(request.TitleKeyword))
            {
                query = query.Where(x => x.Title.ToLower().Contains(request.TitleKeyword.ToLower()));
            }
            if (request.Category.HasValue)
            {
                query = query.Where(x => x.CategoryId == request.Category.Value || x.Category.ParentId == request.Category.Value);
            }
            if (request.SalaryFrom.HasValue)
            {
                query = query.Where(x =>
                 
                    (x.SalaryTo != null && x.SalaryTo >= request.SalaryFrom.Value)
                    ||
                    (x.SalaryTo == null && x.SalaryFrom != null && x.SalaryFrom >= request.SalaryFrom.Value)
                );
            }
            if (!string.IsNullOrEmpty(request.SortBy))
            {
                switch (request.SortBy.ToLower())
                {
                    case "salary_asc":
                        query = query.OrderBy(x => x.SalaryFrom);
                        break;

                    case "salary_desc":
                        query = query.OrderByDescending(x => x.SalaryFrom);
                        break;

                    case "latest":
                        query = query.OrderByDescending(x => x.CreatedAt);
                        break;
                   
                    default:
                        query = query.OrderByDescending(x => x.CreatedAt);
                        break;
                }
            }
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
                City = x.User.CompanyInfo.City.Name ?? "",
                IsActive = x.IsActive,
                IsLiked = x.SavedPositions.Any(sp => sp.UserId == actor.Id)
            });

  


        }
    }
}

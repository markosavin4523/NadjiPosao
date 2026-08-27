using NadjiPosao.Application;
using NadjiPosao.Application.DTO.Response;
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
    public class EfGetMyApplicationQuery : EfUseCase, IGetMyApplicationQuery
    {
        IApplicationUser _actor;
        public EfGetMyApplicationQuery(NadjiPosaoDbContext ctx, IApplicationUser actor) : base(ctx)
        {
            _actor = actor;
        }

        public string Name => "Get my applications list";

        public string Id => "15";

        public PagedResponse<MyApplicationDto> Execute(PagedSearch request)
        {
            IQueryable<JobApplication> query = _ctx.JobApplications.Where(x => x.UserId == _actor.Id);

            return query.Paginate(request, x => new MyApplicationDto
            {
                Id = x.Id,
                Title = x.JobPosition.Title,
                Company = x.JobPosition.User.CompanyInfo.Name ?? "",
                Date = x.CreatedAt,
                Message = x.Message,
                CV = x.CvPath,
                Status = x.Status.Name
            });
        }
    }
}

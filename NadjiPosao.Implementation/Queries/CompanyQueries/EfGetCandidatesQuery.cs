using Microsoft.EntityFrameworkCore;
using NadjiPosao.Application;
using NadjiPosao.Application.DTO.Response;
using NadjiPosao.Application.DTO.Search;
using NadjiPosao.Application.Exceptions;
using NadjiPosao.Application.Extension;
using NadjiPosao.Application.Queries.CompanyQueries;
using NadjiPosao.DataAcess;
using NadjiPosao.Domain;
using NadjiPosao.Implementation.Attributes;
using System;
using System.Collections.Generic;
using System.Text;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace NadjiPosao.Implementation.Queries.CompanyQueries
{
    [AllowForRole(2)]
    public class EfGetCandidatesQuery : EfUseCase, IGetCandidatesQuery
    {
        IApplicationUser _actor;
        public EfGetCandidatesQuery(NadjiPosaoDbContext ctx, IApplicationUser actor) : base(ctx)
        {
            _actor = actor;
        }

        public string Name => "Candidates list";

        public string Id => "18";

        public PagedResponse<CandidateDto> Execute(CandidateSearch search)
        {
            int actorId = _actor.Id; 

            var pos = _ctx.JobPositions.FirstOrDefault(x => x.Id == search.JobPositionId && x.UserId == actorId);
            if (pos == null)
            {
                throw new EntityNotFoundException();
            }
            IQueryable<JobApplication> app = _ctx.JobApplications.Where(x => x.JobPositionId == search.JobPositionId).OrderByDescending(x => x.CreatedAt);

            return app.Paginate(search, x => new CandidateDto
            {
                Id = x.Id,
                FirstName = x.User.ProfileInfo.FirstName ?? "",
                LastName = x.User.ProfileInfo.LastName ?? "",
                Age = x.User != null && x.User.ProfileInfo != null
            ? x.User.ProfileInfo.DateOfBirth.ToAge()
            : 0,
                CV = x.CvPath,
                Message = x.Message,
                Email = x.User != null ? x.User.Email : "",
                Status = x.Status.Name,
                CreatedAt = x.CreatedAt.ToString("dd.MM.yyyy.")
            });


        }
    }
}

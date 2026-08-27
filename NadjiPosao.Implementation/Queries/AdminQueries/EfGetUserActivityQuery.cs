using Microsoft.IdentityModel.Abstractions;
using NadjiPosao.Application.DTO.Response;
using NadjiPosao.Application.Extension;
using NadjiPosao.Application.Queries.AdminQueries;
using NadjiPosao.DataAcess;
using NadjiPosao.Domain;
using NadjiPosao.Implementation.Attributes;
using System;
using System.Collections.Generic;
using System.Text;

namespace NadjiPosao.Implementation.Queries.AdminQueries
{
    [AllowForRole(1)]
    public class EfGetUserActivityQuery : EfUseCase, IGetUserActivityQuery
    {
        public EfGetUserActivityQuery(NadjiPosaoDbContext ctx) : base(ctx)
        {
        }

        public string Name => "Get user activity";

        public string Id => "23";

        public PagedResponse<UserActivityLogDto> Execute(PagedSearch request)
        {
            IQueryable<Domain.LogEntry> query = _ctx.LogEntries.OrderByDescending(x => x.CreatedAt);

            return query.Paginate(request, x => new UserActivityLogDto
            {
                UseCaseData = x.UseCaseData,
                Username = x.Actor,
                ActorId = x.ActorId,
                UseCaseName = x.UseCaseName,
                CreatedAt = x.CreatedAt

            });

        }
    }
}

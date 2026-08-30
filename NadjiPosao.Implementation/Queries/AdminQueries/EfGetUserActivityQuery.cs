using Microsoft.IdentityModel.Abstractions;
using NadjiPosao.Application.DTO.Response;
using NadjiPosao.Application.DTO.Search;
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

        public PagedResponse<UserActivityLogDto> Execute(UserActivitySearch request)
        {
            IQueryable<Domain.LogEntry> query = _ctx.LogEntries.OrderByDescending(x => x.CreatedAt);
            if (!string.IsNullOrEmpty(request.Username))
            {
                query = query.Where(x => x.Actor.Contains(request.Username));
            }
            return query.Paginate(request, x => new UserActivityLogDto
            {
                Id = x.Id,
                UseCaseData = x.UseCaseData,
                Username = x.Actor,
                ActorId = x.ActorId,
                UseCaseName = x.UseCaseName,
                CreatedAt = x.CreatedAt

            });

        }
    }
}

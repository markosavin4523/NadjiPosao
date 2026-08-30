using NadjiPosao.Application.DTO.Response;
using NadjiPosao.Application.DTO.Search;
using System;
using System.Collections.Generic;
using System.Text;

namespace NadjiPosao.Application.Queries.AdminQueries
{
    public interface IGetUserActivityQuery : IQuery<UserActivitySearch, PagedResponse<UserActivityLogDto>>
    {
    }
}

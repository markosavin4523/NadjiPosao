using NadjiPosao.Application.DTO.Response;
using System;
using System.Collections.Generic;
using System.Text;

namespace NadjiPosao.Application.Queries.AdminQueries
{
    public interface IGetUserActivityQuery : IQuery<PagedSearch, PagedResponse<UserActivityLogDto>>
    {
    }
}

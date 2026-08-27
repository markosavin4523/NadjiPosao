using NadjiPosao.Application.DTO.Response;
using System;
using System.Collections.Generic;
using System.Text;

namespace NadjiPosao.Application.Queries.UserQueries
{
    public interface IGetMyApplicationQuery : IQuery<PagedSearch, PagedResponse<MyApplicationDto>>
    {
    }
}

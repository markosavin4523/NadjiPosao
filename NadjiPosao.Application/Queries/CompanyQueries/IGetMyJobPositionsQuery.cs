using NadjiPosao.Application.DTO.Response;
using System;
using System.Collections.Generic;
using System.Text;

namespace NadjiPosao.Application.Queries.CompanyQueries
{
    public interface IGetMyJobPositionsQuery : IQuery<PagedSearch, PagedResponse<JobPositionDto>>
    {

    }
}

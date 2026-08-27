using NadjiPosao.Application.DTO.Response;
using NadjiPosao.Application.DTO.Search;
using NadjiPosao.Domain;
using System;
using System.Collections.Generic;
using System.Text;

namespace NadjiPosao.Application.Queries.UserQueries
{
    public interface IGetJobPositionsQuery : IQuery<JobPositionSearch,PagedResponse<JobPositionDto>>
    {
    }
}

using NadjiPosao.Application.DTO.Response;
using NadjiPosao.Application.DTO.Search;
using System;
using System.Collections.Generic;
using System.Text;

namespace NadjiPosao.Application.Queries.CompanyQueries
{
    public interface IGetCandidatesQuery : IQuery<CandidateSearch, PagedResponse<CandidateDto>>
    {

    }
}

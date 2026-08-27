using NadjiPosao.Application.DTO.Response;
using System;
using System.Collections.Generic;
using System.Text;


namespace NadjiPosao.Application.DTO.Search
{
    public class CandidateSearch : PagedSearch
    {
        public int JobPositionId { get; set; }
    }
}

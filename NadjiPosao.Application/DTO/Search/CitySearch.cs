using NadjiPosao.Application.DTO.Response;
using System;
using System.Collections.Generic;
using System.Diagnostics.Tracing;
using System.Text;

namespace NadjiPosao.Application.DTO.Search
{
    public class CitySearch : PagedSearch
    {
        public string? Keyword { get; set; }
    }
}

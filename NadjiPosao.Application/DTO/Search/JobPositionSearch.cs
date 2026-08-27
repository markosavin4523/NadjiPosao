using NadjiPosao.Application.DTO.Response;
using System;
using System.Collections.Generic;
using System.Text;

namespace NadjiPosao.Application.DTO.Search
{
    public class JobPositionSearch : PagedSearch
    {
        public int? Category { get; set; }

        public decimal? SalaryFrom { get; set; }

        public string? TitleKeyword { get; set; }

        public string? SortBy { get; set; }

    }
}

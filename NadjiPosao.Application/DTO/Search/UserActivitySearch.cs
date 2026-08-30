using NadjiPosao.Application.DTO.Response;
using System;
using System.Collections.Generic;
using System.Text;

namespace NadjiPosao.Application.DTO.Search
{
    public class UserActivitySearch : PagedSearch
    {
        public string? Username { get; set; }
    }
}

using System;
using System.Collections.Generic;
using System.Text;

namespace NadjiPosao.Application.DTO.Response
{
    public class ShowJobPositionDto : JobPositionDto
    {
        public string Description { get; set; }
        public string? CompanyDescription { get; set; }

        public int? SavesCount { get; set; } 
    }
}

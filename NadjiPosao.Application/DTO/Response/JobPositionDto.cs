using System;
using System.Collections.Generic;
using System.Text;

namespace NadjiPosao.Application.DTO.Response
{
    public class JobPositionDto
    {
        public int? Id { get; set; }
        public string CompanyName { get; set; }

        public string Title { get; set; }

        public decimal? SalaryFrom { get; set; }

        public decimal? SalaryTo { get; set; }

        public DateTime Deadline { get; set; } 

        public string Category { get; set; }

        public string City { get; set; }

        public DateTime CreatedAt { get; set; }

        public bool IsActive { get; set; }

        public bool IsLiked { get; set; }   

    }
}

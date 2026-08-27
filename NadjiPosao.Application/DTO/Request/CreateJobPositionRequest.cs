using System;
using System.Collections.Generic;
using System.Text;

namespace NadjiPosao.Application.DTO.Request
{
    public class CreateJobPositionRequest
    {
        public string Title { get; set; }
        public string Description { get; set; }

        public decimal? SalaryFrom { get; set; }

        public decimal? SalaryTo { get; set; }

        public DateTime Deadline { get; set; }

        public int CategoryId { get; set; }

    }
}

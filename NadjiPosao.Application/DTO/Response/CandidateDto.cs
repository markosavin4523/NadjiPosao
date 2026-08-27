using System;
using System.Collections.Generic;
using System.Text;

namespace NadjiPosao.Application.DTO.Response
{
    public class CandidateDto
    {
        public int Id { get; set; }

        public string FirstName { get; set; }

        public string LastName { get; set; }

        public int Age { get; set; }

        public string CV { get; set; }

        public string Message { get; set; }

        public string Status { get; set; }

        public string Email { get; set; }

        public string CreatedAt { get; set; }

    }
}

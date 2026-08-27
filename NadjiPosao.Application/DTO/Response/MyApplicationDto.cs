using System;
using System.Collections.Generic;
using System.Text;

namespace NadjiPosao.Application.DTO.Response
{
    public class MyApplicationDto
    {
        public int Id { get; set; }

        public string Company { get; set; }

        public string Title { get; set; }

        public string Message { get; set; }

        public string CV { get; set; }

        public string Status { get; set; }

        public DateTime Date {  get; set; }
    }
}

using System;
using System.Collections.Generic;
using System.Text;

namespace NadjiPosao.Application.DTO.Request
{
    public class CreateJobApplicationRequest 
    { 
        public int JobPositionId { get; set; }

        public string CvPath { get; set; }

        public string Message { get; set; }

    }
}

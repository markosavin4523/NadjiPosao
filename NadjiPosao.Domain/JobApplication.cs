using System;
using System.Collections.Generic;
using System.Text;

namespace NadjiPosao.Domain
{
    public class JobApplication : Entity
    {
        public string CvPath { get; set; }

        public string Message { get; set; }

        public int JobPositionId { get; set; }

        public int UserId { get; set; }

        public int StatusId { get; set; }

        public virtual JobPosition JobPosition { get; set; }
        public virtual ApplicationStatus Status { get; set; }

        public virtual User User { get; set; }
    }
}

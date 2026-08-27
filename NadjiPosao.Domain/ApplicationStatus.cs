using System;
using System.Collections.Generic;
using System.Text;

namespace NadjiPosao.Domain
{
    public class ApplicationStatus : Entity
    {
        public string Name { get; set; }

        public virtual HashSet<JobApplication> JobApplications { get; set; } = new HashSet<JobApplication>();
    }
}

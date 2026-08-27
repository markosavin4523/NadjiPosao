using System;
using System.Collections.Generic;
using System.Reflection.Metadata;
using System.Text;

namespace NadjiPosao.Domain
{
    public class User : Entity
    {
        public string Username { get; set; }

        public string Password { get; set; }

        public string Email { get; set; }

        public int RoleId { get; set; }

        public string? ActivationCode { get; set; }
        public DateTime? RegisteredAt { get; set; }
        public DateTime? ActivatedAt { get; set; }

        public virtual Role Role { get; set; }

        public virtual ProfileInfo? ProfileInfo { get; set; }

        public virtual CompanyInfo? CompanyInfo { get; set; }

        public virtual HashSet<JobPosition> JobPositions { get; set; } = new HashSet<JobPosition>();
        public virtual HashSet<SavedPosition> SavedPositions { get; set; } = new HashSet<SavedPosition>();
        public virtual HashSet<JobApplication> JobApplications { get; set; } = new HashSet<JobApplication>();



    }
}

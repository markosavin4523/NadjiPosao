using System;
using System.Collections.Generic;
using System.Text;

namespace NadjiPosao.Domain
{
    public class JobPosition : Entity
    {
        public string Title { get; set; }
        public string? Description { get; set; }

        public decimal? SalaryFrom { get; set; }
        public decimal? SalaryTo { get; set; }

        public DateTime Deadline { get; set; }

        public bool IsActive { get; set; }

        public int CategoryId { get; set; }

        public int UserId { get; set; }

        public virtual Category Category { get; set; }

        public virtual User User { get; set; }

        public virtual HashSet<JobApplication> JobApplications { get; set; } = new HashSet<JobApplication>();
        public virtual HashSet<SavedPosition> SavedPositions { get; set; } = new HashSet<SavedPosition>();


    }
}

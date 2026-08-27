using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace NadjiPosao.Domain
{
    public class Category : Entity
    {
        public string Name { get; set; }

        public int? ParentId { get; set; }

        public virtual Category? Parent { get; set; }

        public virtual HashSet<JobPosition> JobPositions { get; set; } = new HashSet<JobPosition>();
    }
}

using System;
using System.Collections.Generic;
using System.Reflection.Metadata;
using System.Text;

namespace NadjiPosao.Domain
{
    public class SavedPosition
    {
        public int Id { get; set; }

        public DateTime CreatedAt { get; set; }
        public int UserId { get; set; }

        public int JobPositionId { get; set; }

        public virtual User User { get; set; }

        public virtual JobPosition JobPosition { get; set; }
    }
}

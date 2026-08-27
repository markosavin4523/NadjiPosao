using System;
using System.Collections.Generic;
using System.Text;

namespace NadjiPosao.Domain
{
    public class UseCase : Entity
    {
        public int RoleId { get; set; }
        
        public int UseCaseId { get; set; }

        public virtual Role Role { get; set; }

    }
}

using System;
using System.Collections.Generic;
using System.Text;

namespace NadjiPosao.Domain
{
    public class Role : Entity
    {
        public string Name { get; set; }

        public virtual HashSet<User> Users { get; set; } = new HashSet<User>();
        public virtual HashSet<UseCase> UseCases { get; set; } = new HashSet<UseCase>();
    }
}

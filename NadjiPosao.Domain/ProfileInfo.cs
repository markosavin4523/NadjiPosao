using System;
using System.Collections.Generic;
using System.Text;

namespace NadjiPosao.Domain
{
    public class ProfileInfo : Entity
    {
        public string FirstName { get; set; }

        public string LastName { get; set; }

        public DateTime DateOfBirth { get; set; }

        public int UserId { get; set; }

        public virtual User User { get; set; }
    }
}

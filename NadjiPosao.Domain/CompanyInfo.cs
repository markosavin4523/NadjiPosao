using System;
using System.Collections.Generic;
using System.Text;

namespace NadjiPosao.Domain
{
    public class CompanyInfo : Entity
    {
        public string Name { get; set; }
        public string? Description { get; set; }
        public string Address { get; set; }

        public string PhoneNumber { get; set; }
        public int CityId { get; set; }

        public int UserId { get; set; }

        public virtual User User { get; set; }
        public virtual City City { get; set; }
    
    }
}

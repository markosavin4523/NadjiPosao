using System;
using System.Collections.Generic;
using System.Text;

namespace NadjiPosao.Application.DTO.Response
{
    public class CompanyInfoDto : AbstractActorInfoDto
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public string Address { get; set; }
        public string City { get; set; }
        public string PhoneNumber { get; set; }
    }
}

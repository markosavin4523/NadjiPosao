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
        public int CityId { get; set; }
        public string PhoneNumber { get; set; }
    }
}

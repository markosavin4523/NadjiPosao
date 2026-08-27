using System;
using System.Collections.Generic;
using System.Text;

namespace NadjiPosao.Application.DTO.Auth
{
    public class RegisterCompanyDto : RegisterDto
    {
        public string Name { get; set; }

        public string? Description { get; set; }

        public string Address { get; set; }

        public string PhoneNumber { get; set; }

        public int CityId { get; set; }
    }
}

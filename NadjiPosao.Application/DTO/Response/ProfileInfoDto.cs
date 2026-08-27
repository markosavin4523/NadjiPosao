using System;
using System.Collections.Generic;
using System.Text;

namespace NadjiPosao.Application.DTO.Response
{
    public class ProfileInfoDto : AbstractActorInfoDto
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public DateTime DateOfBirth { get; set; }
    }
}

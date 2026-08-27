using System;
using System.Collections.Generic;
using System.Text;

namespace NadjiPosao.Application.DTO.Auth
{
    public class RegisterUserDto : RegisterDto
    {
        public string FirstName { get; set; }

        public string LastName { get; set; }

        public DateTime DateOfBirth { get; set; }
    }
}

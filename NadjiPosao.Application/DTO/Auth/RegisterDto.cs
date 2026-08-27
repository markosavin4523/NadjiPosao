using System;
using System.Collections.Generic;
using System.Text;

namespace NadjiPosao.Application.DTO.Auth
{
    public abstract class RegisterDto
    {
        public string Username { get; set; }

        public string Password { get; set; }

        public string ConfirmPassword { get; set; }

        public string Email { get; set; }
    }
}

using Microsoft.Identity.Client;
using NadjiPosao.Application;
using System;
using System.Collections.Generic;
using System.Text;

namespace NadjiPosao.Implementation
{
    public class UnauthorizedUser : IApplicationUser
    {
        public int Id => 0;

        public string Email => "guest@gmail.com";

        public string Username => "unauthorized";

        public string Role => "Unauthorized";

        public IEnumerable<string> AllowedUseCases => 
            new List<string> {"1", "2","3","20" };
    }
}

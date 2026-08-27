using System;
using System.Collections.Generic;
using System.Text;

namespace NadjiPosao.Application
{
    public interface IApplicationUser
    {
        public int Id { get; }

        public string Email { get; }

        public string Username { get; }

        public string Role { get;  }

        public IEnumerable<string> AllowedUseCases { get; }
    }
}

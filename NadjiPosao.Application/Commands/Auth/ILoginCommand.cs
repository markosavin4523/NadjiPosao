using NadjiPosao.Application.DTO.Auth;
using System;
using System.Collections.Generic;
using System.Text;

namespace NadjiPosao.Application.Commands.Auth
{
    internal interface ILoginCommand : ICommand<LoginUserDto>
    {
    }
}

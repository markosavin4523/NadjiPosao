using NadjiPosao.Application.DTO.Request;
using System;
using System.Collections.Generic;
using System.Text;

namespace NadjiPosao.Application.Commands.UserCommands
{
    public interface ICreateJobApplicationCommand : ICommand<CreateJobApplicationRequest>
    {
    }
}

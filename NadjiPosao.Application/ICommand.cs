using System;
using System.Collections.Generic;
using System.Text;

namespace NadjiPosao.Application
{
    public interface ICommand<TRequest> : IUseCase
    {
        void Execute(TRequest data);
    }
}

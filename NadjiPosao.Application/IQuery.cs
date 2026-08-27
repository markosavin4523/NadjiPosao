using System;
using System.Collections.Generic;
using System.Text;

namespace NadjiPosao.Application
{
    public interface IQuery<TParam, TResponse> : IUseCase
        where TResponse : class
    {
        TResponse Execute (TParam request);
    }
}

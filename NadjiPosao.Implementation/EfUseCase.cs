using NadjiPosao.Application;
using NadjiPosao.DataAcess;
using System;
using System.Collections.Generic;
using System.Text;

namespace NadjiPosao.Implementation
{
    public abstract class EfUseCase
    {
        protected readonly NadjiPosaoDbContext _ctx;

        protected EfUseCase(NadjiPosaoDbContext ctx)
        {
            _ctx = ctx;

        }
    }
}

using System;
using System.Collections.Generic;
using System.Text;

namespace NadjiPosao.Application.Logging
{
    public interface IExceptionLogger
    {
        Guid Log(Exception ex);
    }
}

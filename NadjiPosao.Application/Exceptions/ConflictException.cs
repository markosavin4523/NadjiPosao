using System;
using System.Collections.Generic;
using System.Text;

namespace NadjiPosao.Application.Exceptions
{
    public class ConflictException : Exception
    {
        public ConflictException(string msg):base(msg)
        {
            
        }
    }
}

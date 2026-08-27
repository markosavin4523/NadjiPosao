using System;
using System.Collections.Generic;
using System.Text;

namespace NadjiPosao.Application.Exceptions
{
    public class EntityNotFoundException : Exception
    {
        public EntityNotFoundException() : base("Entity not found")
        {

        }
    }
}

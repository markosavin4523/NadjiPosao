using System;
using System.Collections.Generic;
using System.Text;

namespace NadjiPosao.Application.Logging
{
    public interface IUseCaseLogger
    {
        void Log(string username, int id, object data, string usecase);
    }
    public class UseCaseLogEntry
    {
        public string Actor { get; set; }
        public int ActorId { get; set; }
        public object Data { get; set; }
        public string UseCaseName { get; set; }
    }
}

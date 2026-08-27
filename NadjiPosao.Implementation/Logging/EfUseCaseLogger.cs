
using Microsoft.EntityFrameworkCore;
using NadjiPosao.Application.Logging;
using NadjiPosao.DataAcess;
using NadjiPosao.Domain;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace NadjiPosao.Implementation.Logging
{
    public class EfUseCaseLogger : IUseCaseLogger
    {
        private readonly NadjiPosaoDbContext _ctx;
        public EfUseCaseLogger(NadjiPosaoDbContext ctx)
        {
            _ctx = ctx;
        }

        public void Log(string username, int id, object data, string usecase)
        {
            var log = new LogEntry
            {
                Actor = username ?? "Anonymous",
                ActorId = id,
                UseCaseName = usecase,
                UseCaseData = data != null ? JsonSerializer.Serialize(data) : null,
                
            };

            _ctx.LogEntries.Add(log);
            _ctx.SaveChanges();

        }
    }
}

using NadjiPosao.Application;
using NadjiPosao.Application.Commands.UserCommands;
using NadjiPosao.Application.Exceptions;
using NadjiPosao.DataAcess;
using NadjiPosao.Domain;
using NadjiPosao.Implementation.Attributes;
using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;

namespace NadjiPosao.Implementation.Commands.UserCommands
{
    [AllowForRole(3)]
    public class EfUnSaveJobPositionCommand : EfUseCase, IUnSaveJobPositionCommand
    {
        private IApplicationUser _actor;
        public EfUnSaveJobPositionCommand(NadjiPosaoDbContext ctx, IApplicationUser actor) : base(ctx)
        {
            _actor = actor;
        }

        public string Name => "Unsave job position";

        public string Id => "9";

        public void Execute(int id)
        {
            JobPosition job = _ctx.JobPositions.Find(id);
            
            if (job == null)
            {
                throw new EntityNotFoundException();
            }
           
            SavedPosition save = _ctx.SavedPositions.Where(x => x.JobPositionId == id && x.UserId == _actor.Id).FirstOrDefault();

            if (save == null)
            {
                return;
            }

            _ctx.SavedPositions.Remove(save);
            _ctx.SaveChanges();
        }
    }
}

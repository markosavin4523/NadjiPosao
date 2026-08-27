using NadjiPosao.Application;
using NadjiPosao.Application.Commands.UserCommands;
using NadjiPosao.Application.Exceptions;
using NadjiPosao.DataAcess;
using NadjiPosao.Domain;
using NadjiPosao.Implementation.Attributes;
using System;
using System.Collections.Generic;
using System.Text;

namespace NadjiPosao.Implementation.Commands.UserCommands
{
    [AllowForRole(3)]
    public class EfSaveJobPositionCommand : EfUseCase, ISaveJobPositionCommand
    {
        private IApplicationUser _actor;
        public EfSaveJobPositionCommand(NadjiPosaoDbContext ctx, IApplicationUser actor) : base(ctx)
        {
            _actor = actor;
        }

        public string Name => "Save job position";

        public string Id => "8";

        public void Execute(int id)
        {
            JobPosition job = _ctx.JobPositions.FirstOrDefault(x => x.Id == id && x.IsActive);
            User user = _ctx.Users.Find(_actor.Id);
            if (job == null)
            {
                throw new EntityNotFoundException();
            }
            if (user == null)
            {
                throw new UnauthorizedAccessException("Your account is invalid or has been deleted.");
            }

            if (_ctx.SavedPositions.Any(x => x.JobPositionId == id && x.UserId == user.Id))
            {
                return;
            }

            SavedPosition save = new SavedPosition
            {
                JobPositionId= id,
                UserId = _actor.Id
            };

            _ctx.SavedPositions.Add(save);
            _ctx.SaveChanges();

        }
    }
}

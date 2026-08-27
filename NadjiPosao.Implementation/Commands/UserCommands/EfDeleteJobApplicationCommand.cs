using NadjiPosao.Application;
using NadjiPosao.Application.Commands.UserCommands;
using NadjiPosao.Application.Exceptions;
using NadjiPosao.DataAcess;
using NadjiPosao.Domain;
using NadjiPosao.Implementation.Attributes;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace NadjiPosao.Implementation.Commands.UserCommands
{
    [AllowForRole(3)]
    public class EfDeleteJobApplicationCommand : EfUseCase, IDeleteJobApplicationCommand
    {
        private IApplicationUser _actor;
        public EfDeleteJobApplicationCommand(NadjiPosaoDbContext ctx, IApplicationUser actor) : base(ctx)
        {
            _actor = actor;
        }

        public string Name => "Delete job application";

        public string Id => "11";

        public void Execute(int data)
        {
           
            JobApplication application = _ctx.JobApplications.Where(x => x.Id == data && !x.IsDeleted && x.UserId == _actor.Id).FirstOrDefault();

            if (application == null)
            {
                throw new EntityNotFoundException();
            }

            _ctx.JobApplications.Remove(application);
            _ctx.SaveChanges();
        }
    }
}

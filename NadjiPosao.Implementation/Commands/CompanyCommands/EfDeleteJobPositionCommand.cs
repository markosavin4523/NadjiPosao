using Microsoft.EntityFrameworkCore;
using NadjiPosao.Application;
using NadjiPosao.Application.Commands.CompanyCommands;
using NadjiPosao.Application.Commands.UserCommands;
using NadjiPosao.Application.Exceptions;
using NadjiPosao.DataAcess;
using NadjiPosao.Domain;
using NadjiPosao.Implementation.Attributes;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace NadjiPosao.Implementation.Commands.CompanyCommands
{
    [AllowForRole(2)]
    public class EfDeleteJobPositionCommand : EfUseCase, IDeleteJobPositionCommand
    {
        private IApplicationUser _actor;
        public EfDeleteJobPositionCommand(NadjiPosaoDbContext ctx, IApplicationUser actor) : base(ctx)
        {
            _actor = actor;
        }

        public string Name => "Delete job position";

        public string Id => "12";

        public void Execute(int data)
        {
            

            JobPosition pos = _ctx.JobPositions.FirstOrDefault(x => x.UserId == _actor.Id && x.Id == data && x.IsActive);

            if (pos == null)
            {
                throw new EntityNotFoundException();
            }

            pos.IsActive = false;

            _ctx.JobApplications
           .Where(x => x.JobPositionId == data && x.StatusId == 1)
           .ExecuteUpdate(s => s.SetProperty(a => a.StatusId, 3));

            _ctx.SaveChanges();
        }
    }
}

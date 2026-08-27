using FluentValidation;
using NadjiPosao.Application;
using NadjiPosao.Application.Commands.UserCommands;
using NadjiPosao.Application.DTO.Request;
using NadjiPosao.Application.Exceptions;
using NadjiPosao.DataAcess;
using NadjiPosao.Domain;
using NadjiPosao.Implementation.Attributes;
using NadjiPosao.Implementation.Validators;
using System;
using System.Collections.Generic;
using System.Text;

namespace NadjiPosao.Implementation.Commands.UserCommands
{
    [AllowForRole(3)]
    public class EfCreateJobApplicationCommand : EfUseCase, ICreateJobApplicationCommand
    {
        private IApplicationUser _actor;
        private CreateJobApplicationValidator _validator;
        public EfCreateJobApplicationCommand(NadjiPosaoDbContext ctx , IApplicationUser actor, CreateJobApplicationValidator validator) : base(ctx)
        {
            _actor = actor;
            _validator = validator;
        }

        public string Name => "Job application";

        public string Id => "10";

        public void Execute(CreateJobApplicationRequest data)
        {
            _validator.ValidateAndThrow(data);

            if (_ctx.JobApplications.Any(x => x.JobPositionId == data.JobPositionId && x.UserId == _actor.Id))
            {
                throw new ConflictException("You have already applied for this job position.");
            }
            JobPosition pos = _ctx.JobPositions.Find(data.JobPositionId);
            if (pos == null)
            {
                throw new EntityNotFoundException();
            }
            if (pos.Deadline < DateTime.Now)
            {
                throw new ConflictException("The application period has expired.");
            }

            JobApplication application = new JobApplication
            {
                UserId = _actor.Id,
                JobPositionId = data.JobPositionId,
                CvPath = data.CvPath,
                Message = data.Message,
                StatusId = 1

            };
            _ctx.JobApplications.Add(application);
            _ctx.SaveChanges();
        }
    }
}

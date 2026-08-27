using FluentValidation;
using NadjiPosao.Application;
using NadjiPosao.Application.Commands.CompanyCommands;
using NadjiPosao.Application.DTO.Request;
using NadjiPosao.DataAcess;
using NadjiPosao.Domain;
using NadjiPosao.Implementation.Attributes;
using NadjiPosao.Implementation.Validators;
using System;
using System.Collections.Generic;
using System.Text;

namespace NadjiPosao.Implementation.Commands.CompanyCommands
{
    [AllowForRole(2)]
    public class EfCreateJobPositionCommand : EfUseCase, ICreateJobPositionCommand
    {
        private CreateJobPositionValidator _validator;
        private IApplicationUser _actor;
        public EfCreateJobPositionCommand(NadjiPosaoDbContext ctx, CreateJobPositionValidator validator, IApplicationUser actor) : base(ctx)
        {
            _validator = validator;
            _actor = actor;
        }

        public string Name => "Job position create";

        public string Id => "5";

        public void Execute(CreateJobPositionRequest data)
        {
            
            _validator.ValidateAndThrow(data);

            JobPosition job = new JobPosition
            {
                UserId = _actor.Id,

                Title = data.Title,
                Description = data.Description,
                Deadline = data.Deadline,
                SalaryFrom = data.SalaryFrom,
                SalaryTo = data.SalaryTo,
                CategoryId = data.CategoryId,
                IsActive = true
            };

            _ctx.JobPositions.Add(job);
            _ctx.SaveChanges();


        }
    }
}

using FluentValidation;
using NadjiPosao.Application;
using NadjiPosao.Application.DTO.Request;
using NadjiPosao.DataAcess;
using System;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace NadjiPosao.Implementation.Validators
{
    public class CreateJobApplicationValidator : AbstractValidator<CreateJobApplicationRequest>
    {
        private static readonly string[] AllowedExtensions = { ".png", ".pdf" };
        public CreateJobApplicationValidator(NadjiPosaoDbContext ctx, IApplicationUser actor)
        {
            RuleFor(x => x.JobPositionId)
                .NotEmpty()
                .WithMessage("Job position ID is required.")
                .Must(jobPositionId => ctx.JobPositions.Any(jp => jp.Id == jobPositionId))
                .WithMessage("Job position does not exist.");
            RuleFor(x => x.CvPath)
                .NotEmpty()
                .WithMessage("CV path is required.")
                .Must(c => !ctx.JobApplications.Any(x => x.CvPath == c))
                .WithMessage("CV path already exist.");
            RuleFor(x => x.Message)
                .NotEmpty()
                .WithMessage("Message in required.");
           
        }
    }
}

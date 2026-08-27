using FluentValidation;
using NadjiPosao.Application.DTO.Request;
using NadjiPosao.DataAcess;
using System;
using System.Collections.Generic;
using System.Text;

namespace NadjiPosao.Implementation.Validators
{
    public class CreateJobPositionValidator : AbstractValidator<CreateJobPositionRequest>
    {
        private const string required = "Field is required.";

        public CreateJobPositionValidator(NadjiPosaoDbContext ctx)
        {
            this.RuleLevelCascadeMode = CascadeMode.Stop;

            RuleFor(x => x.Title).NotEmpty().WithMessage(required);
            RuleFor(x => x.Description).NotEmpty().WithMessage(required);
            RuleFor(x => x.Deadline).NotEmpty().WithMessage(required);
            RuleFor(x => x.CategoryId).NotEmpty().WithMessage(required);
            RuleFor(x => x.Deadline)
             .GreaterThan(DateTime.UtcNow)
             .WithMessage("Deadline must be in the future.");

            RuleFor(x => x.CategoryId)
                .Must(categoryId => ctx.Categories.Any(c => c.Id == categoryId))
                .WithMessage("Selected category does not exist.");

            RuleFor(x => x)
                .Must(x =>
                {
                    if (!x.SalaryFrom.HasValue || !x.SalaryTo.HasValue)
                    {
                        return true;
                    }
                    return x.SalaryFrom.Value <= x.SalaryTo.Value;
                })
                .WithMessage("Minimun salary cannot be greater than maximum salary.")
                .WithName(nameof(CreateJobPositionRequest.SalaryFrom));


        }
    }
}

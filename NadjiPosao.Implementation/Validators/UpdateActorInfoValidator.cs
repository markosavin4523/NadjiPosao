using FluentValidation;
using NadjiPosao.Application;
using NadjiPosao.Application.DTO.Request;
using NadjiPosao.DataAcess;
using System;
using System.Collections.Generic;
using System.Text;

namespace NadjiPosao.Implementation.Validators
{
    public class UpdateActorInfoValidator : AbstractValidator<UpdateActorInfoRequest>
    {
        public UpdateActorInfoValidator(NadjiPosaoDbContext ctx, IApplicationUser actor)
        {
            this.RuleLevelCascadeMode = CascadeMode.Stop;
            string required = "This field is required.";


            RuleFor(x => x.Email)
                .NotEmpty().WithMessage(required)
                .EmailAddress()
                .Must((dto, email) => !ctx.Users.Any(u => u.Email == email && u.Id != actor.Id))
                .WithMessage("Email is in use.");

            RuleFor(x => x.Username)
                .NotEmpty().WithMessage(required)
                .Matches("^[A-Za-z0-9]+(?:[ _-][A-Za-z0-9]+)*$")
                .WithMessage("Username can only contain letters, numbers, and underscores.")
                .Must((dto, username) => !ctx.Users.Any(u => u.Username == username && u.Id != actor.Id))
                .WithMessage("Username is in use.");

           
            if (actor.Role == "User") 
            {
                RuleFor(x => x.FirstName)
                    .NotEmpty().WithMessage(required)
                    .MinimumLength(3).WithMessage("First name must be at least 3 characters.");

                RuleFor(x => x.LastName)
                    .NotEmpty().WithMessage(required)
                    .MinimumLength(3).WithMessage("Last name must be at least 3 characters.");

                RuleFor(x => x.DateOfBirth)
                    .NotEmpty().WithMessage(required)
                    .LessThan(DateTime.UtcNow).WithMessage("Birth date must be in the past.");
            }

            if (actor.Role == "Company")
            {
                RuleFor(x => x.Name)
                    .NotEmpty().WithMessage(required)
                    .MinimumLength(3).WithMessage("Name must be at least 3 characters.");

                RuleFor(x => x.Address)
                    .NotEmpty().WithMessage(required)
                    .MinimumLength(3).WithMessage("Address must be at least 3 characters.");

                RuleFor(x => x.PhoneNumber)
                    .NotEmpty().WithMessage(required)
                    .Matches(@"^\+[0-9]{3} [0-9]{3} [0-9]{6,}$")
                    .WithMessage("Phone number must be in format: +000 000 000000.");

                RuleFor(x => x.CityId)
                    .NotEmpty().WithMessage(required)
                    .Must(id => ctx.Cities.Any(c => c.Id == id))
                    .WithMessage("The selected city does not exist.");
            }
        }
    }
}

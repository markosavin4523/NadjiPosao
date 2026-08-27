using FluentValidation;
using NadjiPosao.Application.DTO.Auth;
using NadjiPosao.DataAcess;
using System;
using System.Collections.Generic;
using System.Text;

namespace NadjiPosao.Implementation.Validators
{
    public class RegisterCompanyValidator : AbstractValidator<RegisterCompanyDto>
    {
        private const string required = "Field is required.";

        public RegisterCompanyValidator(NadjiPosaoDbContext ctx)
        {
            this.RuleLevelCascadeMode = CascadeMode.Stop;

            RuleFor(x => x.Email).NotEmpty().WithMessage(required)
                .EmailAddress()
                .Must(x => !ctx.Users.Any(u => u.Email == x)).WithMessage("Email is in use");
            RuleFor(x => x.Username).NotEmpty().WithMessage(required)
                                    .Matches("^[A-Za-z0-9]+(?:[ _-][A-Za-z0-9]+)*$").WithMessage("Username can only contain letters, numbers, and underscores.")
                                    .Must(x => !ctx.Users.Any(u => u.Username == x)).WithMessage("Username is in use.");
            RuleFor(x => x.Password).NotEmpty().WithMessage(required).MinimumLength(5).WithMessage("Pasword must be least 5 characters");
            RuleFor(x => x.ConfirmPassword)
                                    .NotEmpty().WithMessage(required)
                                    .Equal(x => x.Password).WithMessage("Passwords do not match.");
            RuleFor(x => x.Name).NotEmpty().WithMessage(required).MinimumLength(3).WithMessage("First name must be least 5 characters");
            RuleFor(x => x.Address).NotEmpty().WithMessage(required).MinimumLength(3).WithMessage("Adress must be least 5 characters");
            RuleFor(x => x.PhoneNumber)
                    .NotEmpty().WithMessage(required)
                    .Matches(@"^\+[0-9]{3} [0-9]{3} [0-9]{6,}$")
                     .WithMessage("Phone number must be in format: +000 000 000000 (e.g. +381 64 1234567).");

            RuleFor(x => x.CityId)
                                    .NotEmpty().WithMessage(required)
                                    .Must(id => ctx.Cities.Any(c => c.Id == id))
                                    .WithMessage("The selected city does not exist.");
        }
    }
}

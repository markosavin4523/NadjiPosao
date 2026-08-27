using FluentValidation;
using NadjiPosao.Application.DTO.Auth;
using NadjiPosao.DataAcess;
using System;
using System.Collections.Generic;
using System.Text;

namespace NadjiPosao.Implementation.Validators
{
    public class RegisterUserValidator : AbstractValidator<RegisterUserDto>
    {
        private const string required = "Field is required.";

        public RegisterUserValidator(NadjiPosaoDbContext ctx)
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


            RuleFor(x => x.DateOfBirth)
            .NotEmpty().WithMessage(required)
            .LessThan(DateTime.UtcNow).WithMessage("Birth date must be in the past.");

            RuleFor(x => x.FirstName).NotEmpty().WithMessage(required).MinimumLength(3).WithMessage("First name must be least 5 characters"); ;
            RuleFor(x => x.LastName).NotEmpty().WithMessage(required).MinimumLength(3).WithMessage("Last name must be least 5 characters"); ;
            //Matches("^(?=.*\\d)(?=.*[a-z])(?=.*[A-Z])(?=.*[\\W_]).{8,}$").WithMessage("Password must be at least 8 characters long and contain at least one uppercase letter, one lowercase letter, one digit, and one special character.");
        }

    }
}

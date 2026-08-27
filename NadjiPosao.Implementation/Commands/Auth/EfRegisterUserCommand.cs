
using FluentValidation;
using NadjiPosao.Application.Commands.Auth;
using NadjiPosao.Application.DTO.Auth;
using NadjiPosao.Application.Emails;
using NadjiPosao.DataAcess;
using NadjiPosao.Domain;
using NadjiPosao.Implementation.Emails;
using NadjiPosao.Implementation.Validators;
using System;
using System.Collections.Generic;
using System.Text;

namespace NadjiPosao.Implementation.Commands.Auth
{
    public class EfRegisterUserCommand : EfUseCase, IRegisterUserCommand
    {
        private readonly RegisterUserValidator _validator;
        private readonly IEmailSender _emailSender;
        private readonly EmailTemplateComposer _composer;
        public EfRegisterUserCommand(NadjiPosaoDbContext ctx, RegisterUserValidator validator, IEmailSender emailSender, EmailTemplateComposer composer) : base(ctx)
        {
            _validator = validator;
            _emailSender = emailSender;
            _composer = composer;
        }

        public string Name => "User registration";

        public string Id => "3";

        public void Execute(RegisterUserDto data)
        {
            _validator.ValidateAndThrow(data);

            string hash = BCrypt.Net.BCrypt.HashPassword(data.Password);

            string activationCode = Guid.NewGuid().ToString();

            string activationUrl = $"http://localhost:5044/api/activate/{activationCode}";

            User user = new User();

            user.Username = data.Username;
            user.Password = hash;
            user.Email = data.Email;
            user.RoleId = 3;
            user.ActivationCode = activationCode;
            user.RegisteredAt = DateTime.UtcNow;

            ProfileInfo profile = new ProfileInfo();
            profile.User = user;
            profile.DateOfBirth = data.DateOfBirth;
            profile.FirstName = data.FirstName;
            profile.LastName = data.LastName;

            _ctx.Users.Add(user);
            _ctx.ProfileInfos.Add(profile);

            var emailData = new
            {
                Username = data.Username,
                Email = data.Email,
                ActivationUrl = activationUrl 
            };

            var html = _composer.GetTemplateContent(EmailTemplate.Register, emailData);

            _emailSender.SendEmail(user.Email, "User registration", html);

            _ctx.SaveChanges();

        }
    }
}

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
    public class EfRegisterCompanyCommand : EfUseCase, IRegisterCompanyCommand
    {
        private readonly RegisterCompanyValidator _validator;
        private readonly IEmailSender _emailSender;
        private readonly EmailTemplateComposer _composer;
        public EfRegisterCompanyCommand(NadjiPosaoDbContext ctx, RegisterCompanyValidator validator, IEmailSender emailSender, EmailTemplateComposer composer) : base(ctx)
        {
            _validator = validator;
            _emailSender = emailSender;
            _composer = composer;
        }

        public string Name => "Company registration";

        public string Id => "2";

        public void Execute(RegisterCompanyDto data)
        {
            _validator.ValidateAndThrow(data);

            string hash = BCrypt.Net.BCrypt.HashPassword(data.Password);

            string activationCode = Guid.NewGuid().ToString();

            string activationUrl = $"http://localhost:5044/api/activate/{activationCode}";

            User user = new User();

            user.Username = data.Username;
            user.Password = hash;
            user.Email = data.Email;
            user.RoleId = 2;
            user.ActivationCode = activationCode;
            user.RegisteredAt = DateTime.UtcNow;

            CompanyInfo company = new CompanyInfo();
            company.Address = data.Address;
            company.User = user;
            company.PhoneNumber = data.PhoneNumber;
            company.CityId = data.CityId;
            company.Name = data.Name;
            company.Description = data.Description;


            _ctx.Users.Add(user);
            _ctx.CompanyInfos.Add(company);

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

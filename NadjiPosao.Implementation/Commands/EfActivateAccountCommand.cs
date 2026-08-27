
using NadjiPosao.Application.Commands;
using NadjiPosao.Application.Emails;
using NadjiPosao.Application.Exceptions;
using NadjiPosao.DataAcess;
using NadjiPosao.Domain;
using NadjiPosao.Implementation.Emails;
using System;
using System.Collections.Generic;
using System.Text;

namespace NadjiPosao.Implementation.Commands
{
    public class EfActivateAccountCommand : EfUseCase, IActivateAccountCommand
    {
        private IEmailSender _sender;
        private EmailTemplateComposer _composer;
        public EfActivateAccountCommand(NadjiPosaoDbContext ctx, IEmailSender sender, EmailTemplateComposer composer) : base(ctx)
        {
            _sender = sender;
            _composer = composer;
        }

        public string Name => "Account activation";

        public string Id => "20";

        public void Execute(string data)
        {
            var user = _ctx.Users.FirstOrDefault(x => x.ActivationCode == data);

            if (user == null)
            {
                throw new EntityNotFoundException();
            }

            if (user.ActivatedAt.HasValue)
            {
                throw new EntityNotFoundException();
            }

            if ((DateTime.UtcNow - user.RegisteredAt.Value).TotalMinutes > 5)
            {
                throw new EntityNotFoundException();
            }

            user.ActivatedAt = DateTime.UtcNow;
            user.ActivationCode = null;

            _ctx.SaveChanges();

            var emailModel = new
            {
                Email = user.Email,
                Username = user.Username
            };

            var html = _composer.GetTemplateContent(EmailTemplate.Activation, emailModel);
            _sender.SendEmail(user.Email, "Account activated", html);
        }
    }
}

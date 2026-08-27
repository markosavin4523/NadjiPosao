using Microsoft.EntityFrameworkCore;
using NadjiPosao.Application;
using NadjiPosao.Application.Commands.CompanyCommands;
using NadjiPosao.Application.DTO.Request;
using NadjiPosao.Application.Emails;
using NadjiPosao.Application.Exceptions;
using NadjiPosao.DataAcess;
using NadjiPosao.Domain;
using NadjiPosao.Implementation.Attributes;
using NadjiPosao.Implementation.Emails;
using System;
using System.Collections.Generic;
using System.Text;

namespace NadjiPosao.Implementation.Commands.CompanyCommands
{
    [AllowForRole(2)]
    public class EfChooseCandidateCommand : EfUseCase, IChooseCandidateCommand
    {
        private IEmailSender _sender;
        private EmailTemplateComposer _composer;
        IApplicationUser _actor;
        public EfChooseCandidateCommand(NadjiPosaoDbContext ctx, IEmailSender sender, EmailTemplateComposer composer, IApplicationUser actor) : base(ctx)
        {
            _sender = sender;
            _composer = composer;
            _actor = actor;
        }

        public string Name => "Choose candidate";

        public string Id => "16";

        public void Execute(ChooseCandidateDto dto)
        {
            var app = _ctx.JobApplications.FirstOrDefault(x => x.Id == dto.JobApplicationId
                                                && x.JobPositionId == dto.JobPositionId
                                                && x.JobPosition.UserId == _actor.Id);

            if (app == null)
            {
                throw new EntityNotFoundException();
            }

            var pos = _ctx.JobPositions.Find(dto.JobPositionId);


            app.StatusId = 2;

            _ctx.SaveChanges();

            User user = app.User;

            var mail = new
            {
                Email = user.Email,
                Username = user.Username,
                Position = pos.Title,
                Company = pos.User.CompanyInfo.Name
            };

            var html = _composer.GetTemplateContent(EmailTemplate.Choosen, mail);
            _sender.SendEmail(user.Email, "Obavestenje o narednom krugu selekcije", html);
        } 
    }
}

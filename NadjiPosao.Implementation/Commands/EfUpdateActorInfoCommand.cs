using FluentValidation;
using Microsoft.EntityFrameworkCore;
using NadjiPosao.Application;
using NadjiPosao.Application.Commands;
using NadjiPosao.Application.DTO.Request;
using NadjiPosao.DataAcess;
using NadjiPosao.Domain;
using NadjiPosao.Implementation.Attributes;
using NadjiPosao.Implementation.Validators;
using System;
using System.Collections.Generic;
using System.Text;

namespace NadjiPosao.Implementation.Commands
{
    [AllowForRole(2)]
    [AllowForRole(3)]
    public class EfUpdateActorInfoCommand : EfUseCase, IUpdateActorInfoCommand
    {
        private UpdateActorInfoValidator _validator;
        private IApplicationUser _actor;
        public EfUpdateActorInfoCommand(NadjiPosaoDbContext ctx, UpdateActorInfoValidator validator, IApplicationUser actor) : base(ctx)
        {
            _validator = validator;
            _actor = actor;
        }

        public string Name => "Update actor profile";

        public string Id => "7";

        public void Execute(UpdateActorInfoRequest data)
        {
             _validator.ValidateAndThrow(data);
            User user = _ctx.Users
                            .Include(u => u.ProfileInfo)
                            .Include(u => u.CompanyInfo)
                            .FirstOrDefault(u => u.Id == _actor.Id);
            if (user == null)
            {
                throw new UnauthorizedAccessException();
            }

            user.Username = data.Username;
            user.Email = data.Email;

//_ctx.Users.Update(user);

            if (_actor.Role == "User")
            {
                user.ProfileInfo.FirstName = data.FirstName;
                user.ProfileInfo.LastName = data.LastName;
                user.ProfileInfo.DateOfBirth = data.DateOfBirth;

               // _ctx.ProfileInfos.Update(user.ProfileInfo);
            }
            else if (_actor.Role == "Company")
            {
               
                user.CompanyInfo.Name = data.Name;
                user.CompanyInfo.Address = data.Address;
                user.CompanyInfo.PhoneNumber = data.PhoneNumber;
                user.CompanyInfo.CityId = data.CityId;
                user.CompanyInfo.Description = data.Description;

               // _ctx.CompanyInfos.Update(user.CompanyInfo);

            }

            _ctx.SaveChanges();
        }
    }
}

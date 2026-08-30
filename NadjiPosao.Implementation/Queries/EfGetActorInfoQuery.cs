using NadjiPosao.Application;
using NadjiPosao.Application.DTO.Response;
using NadjiPosao.Application.Queries;
using NadjiPosao.DataAcess;
using NadjiPosao.Domain;
using NadjiPosao.Implementation.Attributes;
using System;
using System.Collections.Generic;
using System.Text;

namespace NadjiPosao.Implementation.Queries
{
    [AllowForRole(2)]
    [AllowForRole(3)]
    [AllowForRole(1)]
    public class EfGetActorInfoQuery : EfUseCase,IGetActorInfoQuery
    {
        private IApplicationUser _actor;
        public EfGetActorInfoQuery(NadjiPosaoDbContext ctx, IApplicationUser actor) : base(ctx)
        {
            _actor = actor;
        }

        public string Name => "Show profile";

        public string Id => "6";

        public AbstractActorInfoDto Execute(object request)
        {
            User user = _ctx.Users.First(x => x.Id == _actor.Id);

            if (user == null)
            {
                throw new UnauthorizedAccessException();
            }

            if (user.RoleId == 3)
            {
                return new ProfileInfoDto
                {
                    Username = user.Username,
                    Email = user.Email,
                    FirstName = user.ProfileInfo?.FirstName ?? "",
                    LastName = user.ProfileInfo?.LastName ?? "",
                    DateOfBirth = user.ProfileInfo?.DateOfBirth ?? DateTime.Now,
                };
            }

            return new CompanyInfoDto
            {
                Username = user.Username,
                Email = user.Email,
                Name = user.CompanyInfo?.Name ?? "",
                Address = user.CompanyInfo?.Address ?? "",
                City = user.CompanyInfo?.City.Name ?? "",
                PhoneNumber = user.CompanyInfo?.PhoneNumber ?? "",
                Description = user.CompanyInfo?.Description ?? ""
            };
        }
    }
}

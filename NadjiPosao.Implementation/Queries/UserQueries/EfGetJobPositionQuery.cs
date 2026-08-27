using NadjiPosao.Application;
using NadjiPosao.Application.DTO.Response;
using NadjiPosao.Application.Exceptions;
using NadjiPosao.Application.Queries.UserQueries;
using NadjiPosao.DataAcess;
using NadjiPosao.Domain;
using NadjiPosao.Implementation.Attributes;
using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;

namespace NadjiPosao.Implementation.Queries.UserQueries
{
    [AllowForRole(3)]
    public class EfGetJobPositionQuery : EfUseCase, IGetJobPositionQuery
    {
        IApplicationUser actor;
        public EfGetJobPositionQuery(NadjiPosaoDbContext ctx, IApplicationUser actor) : base(ctx)
        {
            this.actor = actor;
        }

        public string Name => "Show job position";

        public string Id =>"13";

        public ShowJobPositionDto Execute(int id)
        {
            JobPosition x = _ctx.JobPositions.Find(id);
            if (x == null)
            {
                throw new EntityNotFoundException();
            }
            ShowJobPositionDto dto = new ShowJobPositionDto
            {
                Id = x.Id,
                Title = x.Title,
                CompanyName = x.User.CompanyInfo?.Name ?? "",
                Category = x.Category.Name,
                Deadline = x.Deadline,
                SalaryFrom = x.SalaryFrom ?? null,
                SalaryTo = x.SalaryTo ?? null,
                CreatedAt = x.CreatedAt,
                City = x.User.CompanyInfo?.City.Name ?? "",
                CompanyDescription = x.User.CompanyInfo?.Description,
                IsActive = x.IsActive,
                IsLiked = x.SavedPositions.Any(sp => sp.UserId == actor.Id),
                Description = x.Description,
                SavesCount = x.SavedPositions.Count()
            };
            return dto;
        }
    }
}

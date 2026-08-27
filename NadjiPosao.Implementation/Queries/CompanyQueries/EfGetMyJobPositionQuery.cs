using NadjiPosao.Application;
using NadjiPosao.Application.DTO.Response;
using NadjiPosao.Application.Exceptions;
using NadjiPosao.Application.Queries.CompanyQueries;
using NadjiPosao.DataAcess;
using NadjiPosao.Domain;
using NadjiPosao.Implementation.Attributes;
using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;

namespace NadjiPosao.Implementation.Queries.CompanyQueries
{
    [AllowForRole(2)]
    public class EfGetMyJobPositionQuery : EfUseCase, IGetMyJobPositionQuery
    {
        IApplicationUser _actor;
        public EfGetMyJobPositionQuery(NadjiPosaoDbContext ctx, IApplicationUser actor) : base(ctx)
        {
            _actor = actor;
        }

        public string Name => "show my job position ad";

        public string Id => "19";

        public ShowJobPositionDto Execute(int id)
        {
        
            var x = _ctx.JobPositions.FirstOrDefault(x => x.Id == id && x.UserId == _actor.Id);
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
                SalaryFrom = x.SalaryFrom,
                SalaryTo = x.SalaryTo,
                CreatedAt = x.CreatedAt,
                IsActive = x.IsActive,
                IsLiked = x.SavedPositions.Any(sp => sp.UserId == _actor.Id),
                Description = x.Description,
                SavesCount = x.SavedPositions.Count()
            };
            return dto;
        }
    }
}

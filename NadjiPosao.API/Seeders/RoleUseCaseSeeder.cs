using NadjiPosao.Application;
using NadjiPosao.DataAcess;
using NadjiPosao.Domain;
using NadjiPosao.Implementation.Attributes;
using NadjiPosao.Implementation.Commands.Auth;
using System.Reflection;
using System.Runtime.Serialization;

namespace NadjiPosao.API.Seeders
{
    public class RoleUseCaseSeeder
    {
        public static void Seed(NadjiPosaoDbContext ctx)
        {
      
            if (ctx.UseCases.Any()) return;

            var useCaseTypes = typeof(EfRegisterCompanyCommand).Assembly.GetTypes()
                .Where(t => typeof(IUseCase).IsAssignableFrom(t) && !t.IsInterface && !t.IsAbstract);

            foreach (var type in useCaseTypes)
            {
                
                var dummyInstance = (IUseCase)FormatterServices.GetUninitializedObject(type);

                int useCaseId = int.Parse(dummyInstance.Id.ToString());

                var attributes = type.GetCustomAttributes<AllowForRoleAttribute>();

                foreach (var attr in attributes)
                {
                 
                    bool exists = ctx.UseCases.Any(x => x.RoleId == attr.RoleId && x.UseCaseId == useCaseId);

                    if (!exists)
                    {
                        ctx.UseCases.Add(new UseCase
                        {
                            RoleId = attr.RoleId,
                            UseCaseId = useCaseId
                        });
                    }
                }
            }
            ctx.SaveChanges();
        }
    }
}

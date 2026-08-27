
using NadjiPosao.API.JWT;
using NadjiPosao.API.Logging;
using NadjiPosao.Application;
using NadjiPosao.Application.Commands;
using NadjiPosao.Application.Commands.Auth;
using NadjiPosao.Application.Commands.CompanyCommands;
using NadjiPosao.Application.Commands.UserCommands;
using NadjiPosao.Application.Emails;
using NadjiPosao.Application.Logging;
using NadjiPosao.Application.Queries;
using NadjiPosao.Application.Queries.AdminQueries;
using NadjiPosao.Application.Queries.CompanyQueries;
using NadjiPosao.Application.Queries.UserQueries;
using NadjiPosao.DataAcess;
using NadjiPosao.Implementation;
using NadjiPosao.Implementation.Commands;
using NadjiPosao.Implementation.Commands.Auth;
using NadjiPosao.Implementation.Commands.CompanyCommands;
using NadjiPosao.Implementation.Commands.UserCommands;
using NadjiPosao.Implementation.Emails;
using NadjiPosao.Implementation.Logging;
using NadjiPosao.Implementation.Queries;
using NadjiPosao.Implementation.Queries.AdminQueries;
using NadjiPosao.Implementation.Queries.CompanyQueries;
using NadjiPosao.Implementation.Queries.UserQueries;
using NadjiPosao.Implementation.Validators;
using Newtonsoft.Json;
using System.IdentityModel.Tokens.Jwt;

namespace NadjiPosao.API
{
    public static class ApiExtension
    {
        public static void SetupApplication(this IServiceCollection services, AppSettings settings)
        {
            services.AddSingleton(settings);
            services.AddTransient(x => new NadjiPosaoDbContext(settings.ConnString));
            services.AddTransient<IExceptionLogger, ConsoleExceptionLogger>();
            services.AddTransient<IUseCaseLogger, EfUseCaseLogger>();


            services.AddTransient<IGetJobPositionsQuery, EfGetJobPositionsQuery>();
            services.AddTransient<IGetSavedPositions, EfGetSavedPositions>();

            services.AddTransient<IGetJobPositionQuery, EfGetJobPositionQuery>();
            services.AddTransient<ICreateJobPositionCommand, EfCreateJobPositionCommand>();
            services.AddTransient<ISaveJobPositionCommand, EfSaveJobPositionCommand>();
            services.AddTransient<IUnSaveJobPositionCommand, EfUnSaveJobPositionCommand>();
            services.AddTransient<IDeleteJobPositionCommand, EfDeleteJobPositionCommand>();

            services.AddTransient<ICreateJobApplicationCommand, EfCreateJobApplicationCommand>();
            services.AddTransient<IGetMyApplicationQuery, EfGetMyApplicationQuery>();
            services.AddTransient<IDeleteJobApplicationCommand, EfDeleteJobApplicationCommand>();

            services.AddTransient<IGetCandidatesQuery, EfGetCandidatesQuery>();
            services.AddTransient<IGetMyJobPositionsQuery, EfGetMyJobPositionsQuery>();
            services.AddTransient<IGetMyJobPositionQuery, EfGetMyJobPositionQuery>();
            services.AddTransient<IChooseCandidateCommand, EfChooseCandidateCommand>();

            services.AddTransient<IGetUserActivityQuery, EfGetUserActivityQuery>();
            


            services.AddTransient<IGetActorInfoQuery, EfGetActorInfoQuery>();
            services.AddTransient<IUpdateActorInfoCommand, EfUpdateActorInfoCommand>();


            services.AddTransient<IGetCitiesQuery, EfGetCitiesQuery>();
            services.AddTransient<IApplicationUser, UnauthorizedUser>();
            services.AddTransient<IRegisterUserCommand, EfRegisterUserCommand>();
            services.AddTransient<IRegisterCompanyCommand, EfRegisterCompanyCommand>();

            services.AddTransient<IGetChildCategoriesQuery, EfGetChildCategoriesQuery>();
            services.AddTransient<IGetRootCategoriesQuery, EfGetRootCategoriesQuery>();

            services.AddTransient<IFileStorageService, DiskFileStorageService>();

            //handlers
            services.AddTransient<UseCaseHandler>();
            services.AddTransient<JwtHandler>();

            //validators
            services.AddTransient<RegisterUserValidator>();
            services.AddTransient<RegisterCompanyValidator>();
            services.AddTransient<CreateJobPositionValidator>();
            services.AddTransient<CreateJobApplicationValidator>();
            services.AddTransient<UpdateActorInfoValidator>();

            services.AddTransient<EmailTemplateComposer>();
            services.AddSingleton<IEmailSender, SmtpEmailSender>(x =>
            {
                return new SmtpEmailSender(settings.EmailSettings.FromEmail, settings.EmailSettings.AppPassword);
            });
            services.AddTransient<IActivateAccountCommand, EfActivateAccountCommand>();


            services.AddTransient<IApplicationUser>(container =>
            {
                var accessor = container.GetService<IHttpContextAccessor>();

                if (accessor.HttpContext == null)
                {
                    return new UnauthorizedUser();
                }

                if (!accessor.HttpContext.Request.Headers.ContainsKey("Authorization"))
                {
                    return new UnauthorizedUser();
                }

                var header = accessor.HttpContext.Request.Headers.Authorization;
                var headerParts = header.ToString().Split(" ");

                if (headerParts.Count() != 2 || headerParts[0] != "Bearer")
                {
                    return new UnauthorizedUser();
                }

                var token = headerParts[1];

                var handler = new JwtSecurityTokenHandler();
                var jwtToken = handler.ReadJwtToken(token);

               

                var useCasesClaim = jwtToken.Claims.FirstOrDefault(x => x.Type == "UseCaseIds")?.Value;

                var useCaseIds = !string.IsNullOrEmpty(useCasesClaim)
                    ? JsonConvert.DeserializeObject<List<string>>(useCasesClaim)
                     : new List<string>();

                return new JwtUser
                {
                    Id = int.Parse(jwtToken.Claims.FirstOrDefault(x => x.Type == "Id").Value),
                    Username = jwtToken.Claims.FirstOrDefault(x => x.Type == "Username").Value,
                    Email = jwtToken.Claims.FirstOrDefault(x => x.Type == "Email").Value,
                    Role = jwtToken.Claims.FirstOrDefault(x => x.Type == "Role").Value,
                    AllowedUseCases = useCaseIds,
                };
            });
        }
    }
}

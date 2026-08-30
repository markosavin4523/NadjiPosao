using Bogus;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using NadjiPosao.API.Seeders;
using NadjiPosao.DataAcess;
using NadjiPosao.Domain;

namespace NadjiPosao.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SeedController : ControllerBase
    {
        private readonly NadjiPosaoDbContext _context;

        public SeedController(NadjiPosaoDbContext context)
        {
            _context = context;
        }

        [HttpGet("role")]
        public IActionResult SeedRole()
        {
            RoleUseCaseSeeder.Seed(_context);
            return Ok();
        }

            [HttpGet]
        public IActionResult Seed()
        {
            if (_context.Roles.Any())
                return BadRequest("Database is alredy filled");

            var faker = new Faker("en");

          
            var roleAdmin = new Role { Name = "Admin" };
            var roleCompany = new Role { Name = "Company" };
            var roleUser = new Role { Name = "User" };
            _context.Roles.AddRange(roleAdmin, roleCompany, roleUser);

            
            var gradovi = new[]
            {
            "Beograd", "Novi Sad", "Niš", "Kragujevac", "Subotica",
            "Zrenjanin", "Pančevo", "Čačak", "Novi Pazar", "Kraljevo",
            "Leskovac", "Smederevo", "Valjevo", "Vranje", "Šabac",
            "Užice", "Požarevac", "Pirot", "Zaječar", "Sombor"
        }.Select(g => new City { Name = g }).ToList();
            _context.Cities.AddRange(gradovi);
            _context.SaveChanges();

            var astatuses = new List<ApplicationStatus>
            {
                new ApplicationStatus { Name = "Pending" },
                new ApplicationStatus { Name = "Accepted" },
                new ApplicationStatus { Name = "Rejected" }
            };
            _context.ApplicationStatuses.AddRange(astatuses);
            _context.SaveChanges();

            var rootCategoryNames = new[]
{
    "Informacione tehnologije", "Finansije", "Marketing", "Ljudski resursi", "Pravo"
};
            var rootCategories = rootCategoryNames
                .Select(name => new Category { Name = name })
                .ToList();
            _context.Categories.AddRange(rootCategories);
            _context.SaveChanges();

            var subCategoryNames = new[]
            {
    "Web razvoj", "Računovodstvo", "Digitalni marketing", "Regrutacija", "Korporativno pravo"
};
            var subCategories = subCategoryNames
                .Select((name, i) => new Category
                {
                    Name = name,
                    ParentId = rootCategories[i].Id
                })
                .ToList();
            _context.Categories.AddRange(subCategories);
            _context.SaveChanges();

            var allCategories = rootCategories.Concat(subCategories).ToList();

      
           

            var companyUserFaker = new Faker<User>("en")
                .RuleFor(u => u.Username, f => f.Internet.UserName() + f.UniqueIndex)
                .RuleFor(u => u.Password, f => BCrypt.Net.BCrypt.HashPassword("password123"))
                .RuleFor(u => u.Email, f => f.UniqueIndex + f.Internet.Email())
                .RuleFor(u => u.RoleId, _ => roleCompany.Id)
                .RuleFor(u => u.ActivationCode, f => f.Random.Guid().ToString()); 
              

            var companyUsers = companyUserFaker.Generate(5);
            _context.Users.AddRange(companyUsers);
            _context.SaveChanges();

            var companyInfoFaker = new Faker<CompanyInfo>("en")
                .RuleFor(c => c.Name, f => f.Company.CompanyName())
                .RuleFor(c => c.Description, f => f.Company.CatchPhrase())
                .RuleFor(c => c.Address, f => f.Address.StreetAddress())
                .RuleFor(c => c.PhoneNumber, f => f.Phone.PhoneNumber("06########"))
                .RuleFor(c => c.CityId, f => f.PickRandom(gradovi).Id);

            var companyInfos = new List<CompanyInfo>();
            for (int i = 0; i < 5; i++)
            {
                var info = companyInfoFaker.Generate();
                info.UserId = companyUsers[i].Id;
                companyInfos.Add(info);
            }
            _context.CompanyInfos.AddRange(companyInfos);
            _context.SaveChanges();

            var jobPositionFaker = new Faker<JobPosition>("en")
                .RuleFor(j => j.Title, f => f.Name.JobTitle())
                .RuleFor(j => j.Description, f => f.Lorem.Paragraph())
                .RuleFor(j => j.SalaryFrom, f => f.Random.Decimal(500, 1500))
                .RuleFor(j => j.SalaryTo, (f, j) => j.SalaryFrom + f.Random.Decimal(200, 800))
                .RuleFor(j => j.Deadline, f => f.Date.Future(1))
                .RuleFor(j => j.IsActive, _ => true);

            var jobPositions = new List<JobPosition>();
            foreach (var company in companyUsers)
            {
                for (int j = 0; j < 2; j++)
                {
                    var position = jobPositionFaker.Generate();
                    position.UserId = company.Id;
                    position.CategoryId = faker.PickRandom(allCategories).Id;
                    jobPositions.Add(position);
                }
            }
            _context.JobPositions.AddRange(jobPositions);
            _context.SaveChanges();

            var regularUserFaker = new Faker<User>("en")
                .RuleFor(u => u.Username, f => f.Internet.UserName() + f.UniqueIndex)
                .RuleFor(u => u.Password, f => BCrypt.Net.BCrypt.HashPassword("password123"))
                .RuleFor(u => u.Email, f => f.UniqueIndex + f.Internet.Email())
                .RuleFor(u => u.RoleId, _ => roleUser.Id)
                .RuleFor(u => u.ActivationCode, f => f.Random.Guid().ToString());
          

            var regularUsers = regularUserFaker.Generate(5);
            _context.Users.AddRange(regularUsers);
            _context.SaveChanges();

            var profileInfoFaker = new Faker<ProfileInfo>("en")
                .RuleFor(p => p.FirstName, f => f.Name.FirstName())
                .RuleFor(p => p.LastName, f => f.Name.LastName())
                .RuleFor(p => p.DateOfBirth, f => f.Date.Past(30, DateTime.Now.AddYears(-18)));

            var profileInfos = new List<ProfileInfo>();
            foreach (var user in regularUsers)
            {
                var profile = profileInfoFaker.Generate();
                profile.UserId = user.Id;
                profileInfos.Add(profile);
            }
            _context.ProfileInfos.AddRange(profileInfos);
            _context.SaveChanges();

            var jobApplicationFaker = new Faker<JobApplication>("en")
                .RuleFor(a => a.CvPath, f => $"cv/{f.System.FileName("pdf")}")
                .RuleFor(a => a.Message, f => f.Lorem.Paragraph())
                .RuleFor(a => a.StatusId, f => f.Random.Int(1, 3));

            var jobApplications = new List<JobApplication>();
            foreach (var user in regularUsers)
            {
                var positions = faker.PickRandom(jobPositions, 2).ToList();
                foreach (var position in positions)
                {
                    var application = jobApplicationFaker.Generate();
                    application.UserId = user.Id;
                    application.JobPositionId = position.Id;
                    jobApplications.Add(application);
                }
            }
            _context.JobApplications.AddRange(jobApplications);
            _context.SaveChanges();


            var savedPositions = new List<SavedPosition>();
            foreach (var user in regularUsers)
            {
                var positions = faker.PickRandom(jobPositions, 2).ToList();
                foreach (var position in positions)
                {
                    if (!savedPositions.Any(s => s.UserId == user.Id && s.JobPositionId == position.Id))
                    {
                        savedPositions.Add(new SavedPosition
                        {
                            UserId = user.Id,
                            JobPositionId = position.Id
                        });
                    }
                }
            }
            _context.SavedPositions.AddRange(savedPositions);
           
            _context.SaveChanges();

            var adminUser = new User
            {
                Username = "admin",
                Password = BCrypt.Net.BCrypt.HashPassword("admin123"),
                Email = "admin@nadjiposao.com",
                RoleId = roleAdmin.Id,
                ActivationCode = Guid.NewGuid().ToString(),
                ActivatedAt = DateTime.Now,

            };
            var companyUser = new User
            {
                Username = "companyMarko",
                Password = BCrypt.Net.BCrypt.HashPassword("marko123"),
                Email = "markoc@nadjiposao.com",
                RoleId = roleCompany.Id,
                ActivationCode = Guid.NewGuid().ToString(),

            };
            var useruser = new User
            {
                Username = "marko",
                Password = BCrypt.Net.BCrypt.HashPassword("marko123"),
                Email = "markoun@nadjiposao.com",
                RoleId = roleUser.Id,
                ActivationCode = Guid.NewGuid().ToString(),

            };
            _context.Users.AddRange(adminUser, useruser, companyUser);
            _context.SaveChanges();

            var companyinfo = new CompanyInfo
            {
                Name = "MArko Kompanija",
                Description = "opis markove kompanije",
                Address = "petra drapsina kompanija 54",
                PhoneNumber = "0645454545",
                CityId = 2,
                User = companyUser

            };
            var profileinfo = new ProfileInfo
            {
                FirstName = "Marko",
                LastName = "Savin",
                DateOfBirth = new DateTime(2002, 3, 3),
                User = useruser
            };
            _context.ProfileInfos.Add(profileinfo);
            _context.CompanyInfos.Add(companyinfo);
            _context.SaveChanges();

            return Ok(new
            {
                message = "Seed completed!",
                roles = 3,
                cities = gradovi.Count,
                categories = allCategories.Count,
                companies = companyUsers.Count,
                users = regularUsers.Count,
                positions = jobPositions.Count,
                apications = jobApplications.Count,
                savedPositions = savedPositions.Count
            });
        }
    }
}

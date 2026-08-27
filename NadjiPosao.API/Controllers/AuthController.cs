using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NadjiPosao.API.DTO;
using NadjiPosao.API.JWT;
using NadjiPosao.Application.Emails;
using NadjiPosao.DataAcess;
using NadjiPosao.Domain;
using NadjiPosao.Implementation.Emails;
using System.IdentityModel.Tokens.Jwt;
using System.Reflection.Metadata;

namespace NadjiPosao.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private NadjiPosaoDbContext _context;
        private JwtHandler _handler;

        public AuthController(NadjiPosaoDbContext context, JwtHandler handler)
        {
            _context = context;
            _handler = handler;
        }
        [HttpPost]
        public IActionResult Login(
    [FromBody] LoginRequest request,
    [FromServices] EmailTemplateComposer composer,
    [FromServices] IEmailSender emailSender)
        {
            if (request == null)
            {
                return BadRequest("Podaci za prijavu nisu poslati.");
            }

            User user = _context.Users.FirstOrDefault(u => u.Username == request.Username);

            if (user == null)
            {
                return Unauthorized(); 
            }

           
            if (!BCrypt.Net.BCrypt.Verify(request.Password, user.Password))
            {
                return Unauthorized();
            }

      
            if (!user.ActivatedAt.HasValue)
            {
                
                double minutesPassed = (DateTime.UtcNow - user.RegisteredAt.Value).TotalMinutes;

                if (minutesPassed > 5)
                {
                   
                    user.ActivationCode = Guid.NewGuid().ToString();
                    user.RegisteredAt = DateTime.UtcNow;

                    _context.SaveChanges();
                    string activationUrl = $"http://localhost:5044/api/activate/{user.ActivationCode}";

                    var emailModel = new
                    {
                        FirstName = user.Username, 
                        Email = user.Email,
                        ActivationUrl = activationUrl
                    };

              
                    var html = composer.GetTemplateContent(EmailTemplate.Register, emailModel);
                    emailSender.SendEmail(user.Email, "Novi aktivacioni link", html);

                    return Unauthorized(new
                    {
                        message = "Vaš nalog nije aktiviran. Prethodni aktivacioni kod je istekao, pa vam je upravo poslat novi email sa novim aktivacionim linkom."
                    });
                }

               
                return Unauthorized(new
                {
                    message = "Vaš nalog nije aktiviran. Aktivacioni email vam je već poslat. Molimo proverite vaš Inbox ili Spam folder (link važi 5 minuta)."
                });
            }

            
            return Ok(_handler.MakeToken(user));
        }
        [HttpPost("logout")]
        public IActionResult Logout()
        {
            if (!Request.Headers.ContainsKey("Authorization"))
            {
                return NotFound();
            }

            var header = Request.Headers["Authorization"];

            var headerParts = header.ToString().Split(" ");

            if (headerParts.Count() != 2 || headerParts[0] != "Bearer")
            {
                return NotFound();
            }

            var token = headerParts[1];

            var handler = new JwtSecurityTokenHandler();
            var jwtToken = handler.ReadJwtToken(token);

            string tokenId = jwtToken.Claims.FirstOrDefault(x => x.Type == "TokenId").Value;

            

            AuthToken jwt = _context.AuthTokens
                                   .Include(x => x.RefreshToken)
                                   .FirstOrDefault(x => x.TokenId == tokenId);

            if (jwt == null)
            {
                return NotFound();
            }

            var now = DateTime.UtcNow;

            if (!jwt.InvalidatedAt.HasValue)
            {
                jwt.InvalidatedAt = now;
            }

            if (!jwt.RefreshToken.InvalidatedAt.HasValue)
            {
                jwt.RefreshToken.InvalidatedAt = now;
            }

            _context.SaveChanges();

            return NoContent();
        }
        [HttpPost("refresh")]
        public IActionResult Refresh([FromBody] RefreshTokenRequest request)
        {
            var refreshToken = _context.AuthTokens
                                       .Include(x => x.JwtToken)
                                       .Include(x => x.User)
                                       .FirstOrDefault(x => x.TokenId == request.RefreshToken);

            if (refreshToken == null)
            {
                return NotFound();
            }

            if (DateTime.UtcNow > refreshToken.ExpiresAt)
            {
                return Unauthorized();
            }

            if (refreshToken.InvalidatedAt.HasValue)
            {
                return Unauthorized();
            }

            refreshToken.JwtToken.InvalidatedAt = DateTime.UtcNow;
            refreshToken.InvalidatedAt = DateTime.UtcNow;

            return Ok(_handler.MakeToken(refreshToken.User));
        }
    }
}

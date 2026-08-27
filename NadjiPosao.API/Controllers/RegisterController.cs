using Microsoft.AspNetCore.Mvc;
using NadjiPosao.Application.Commands;
using NadjiPosao.Application.Commands.Auth;
using NadjiPosao.Application.DTO.Auth;
using NadjiPosao.Implementation;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace NadjiPosao.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RegisterController : ControllerBase
    {
        private UseCaseHandler _handler;

        public RegisterController(UseCaseHandler handler)
        {
            _handler = handler;
        }
        // POST api/<RegisterController>
        [HttpPost("company")]
        public IActionResult Post([FromServices] IRegisterCompanyCommand cmd,
                         [FromBody] RegisterCompanyDto dto)
        {
            _handler.ExecuteCommand(cmd, dto);
            return StatusCode(201);
        }
        
        [HttpPost("user")]
        public IActionResult Post([FromServices] IRegisterUserCommand cmd,
                         [FromBody] RegisterUserDto dto)
        {
            _handler.ExecuteCommand(cmd, dto);
            return StatusCode(201);
        }
        [HttpGet("/api/activate/{code}")]
        public IActionResult Activate(string code,
            [FromServices] IActivateAccountCommand cmd,
            [FromServices] UseCaseHandler handler)
        {
            handler.ExecuteCommand(cmd, code);
            return Content(
        "<html><body style='font-family:sans-serif; text-align:center; padding-top:50px;'>" +
        "<h1 style='color:green;'>Uspesna aktivacija!</h1>" +
        "<p>Vas nalog je uspesno aktiviran. Mozete se prijaviti na aplikaciju.</p>" +
        "</body></html>",
        "text/html"
    );
        }


    }
}

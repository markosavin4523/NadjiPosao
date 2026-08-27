using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NadjiPosao.Application.Commands;
using NadjiPosao.Application.DTO.Request;
using NadjiPosao.Application.Queries;
using NadjiPosao.Implementation;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace NadjiPosao.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProfileController : ControllerBase
    {
        private UseCaseHandler _handler;
        public ProfileController(UseCaseHandler handler)
        {
            _handler = handler;
        }
      
        [HttpGet]
        [Authorize]
        public IActionResult Get([FromServices] IGetActorInfoQuery query)
        {
            return Ok(_handler.ExecuteQuery(query, new object()));
        }

       
        [HttpPut()]
        public IActionResult Put([FromServices] IUpdateActorInfoCommand cmd,
                        [FromBody] UpdateActorInfoRequest dto)
        {
            _handler.ExecuteCommand(cmd, dto);
            return NoContent();

        }

    }
}

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NadjiPosao.Application.Commands.CompanyCommands;
using NadjiPosao.Application.Commands.UserCommands;
using NadjiPosao.Application.DTO.Request;
using NadjiPosao.Application.DTO.Response;
using NadjiPosao.Application.DTO.Search;
using NadjiPosao.Application.Queries.UserQueries;
using NadjiPosao.Implementation;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace NadjiPosao.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class JobPositionController : ControllerBase
    {
        private UseCaseHandler _handler;

        public JobPositionController(UseCaseHandler handler)
        {
            _handler = handler;
        }
        [HttpGet]
        [Authorize]
        public IActionResult Get([FromServices] IGetJobPositionsQuery query,
                                 [FromQuery] JobPositionSearch search)
        {
            return Ok(_handler.ExecuteQuery(query, search));
        }

        // GET api/<JobPositionController>/5
        [HttpGet("{id}")]
        [Authorize]
        public IActionResult Get(int id,[FromServices] IGetJobPositionQuery query)
        {
            return Ok(_handler.ExecuteQuery(query, id));
        }

        
        [HttpPost]
        [Authorize]
        public IActionResult Post([FromServices] ICreateJobPositionCommand cmd,
                         [FromBody] CreateJobPositionRequest request)
        {
            _handler.ExecuteCommand(cmd, request);
            return StatusCode(201);
        }

        [HttpDelete("{id}")]
        [Authorize]
        public IActionResult Delete([FromServices] IDeleteJobPositionCommand cmd,
                            int id)
        {
            _handler.ExecuteCommand(cmd, id);
            return NoContent();
        }

        [HttpPost("{id}/save")]
        [Authorize]
        public IActionResult Save([FromServices] ISaveJobPositionCommand cmd,
                            int id)
        {
            _handler.ExecuteCommand(cmd, id);
            return StatusCode(201);
        }
        [HttpDelete("{id}/save")]
        [Authorize]
        public IActionResult Unsave([FromServices] IUnSaveJobPositionCommand cmd,
                            int id)
        {
            _handler.ExecuteCommand(cmd, id);
            return NoContent();
        }

        [HttpGet("saved")]
        [Authorize]
        public IActionResult Get([FromServices] IGetSavedPositions query,
                                 [FromQuery] PagedSearch search)
        {
            return Ok(_handler.ExecuteQuery(query, search));
        }
    }
}

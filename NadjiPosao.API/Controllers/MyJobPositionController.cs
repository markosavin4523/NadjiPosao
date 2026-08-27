using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NadjiPosao.Application.Commands.CompanyCommands;
using NadjiPosao.Application.DTO.Request;
using NadjiPosao.Application.DTO.Response;
using NadjiPosao.Application.DTO.Search;
using NadjiPosao.Application.Queries.CompanyQueries;
using NadjiPosao.Implementation;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace NadjiPosao.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MyJobPositionController : ControllerBase
    {
        private UseCaseHandler _handler;

        public MyJobPositionController(UseCaseHandler handler)
        {
            _handler = handler;
        }
        [HttpGet]
        [Authorize]
        public IActionResult Get([FromQuery] PagedSearch search, [FromServices] IGetMyJobPositionsQuery query)
        {
            return Ok(_handler.ExecuteQuery(query, search));
        }

        
        [HttpGet("{id}")]
        [Authorize]
        public IActionResult Get(int id, [FromServices] IGetMyJobPositionQuery query)
        {
            return Ok(_handler.ExecuteQuery(query, id));
        }
        [HttpGet("{id}/candidates")]
        [Authorize]
        public IActionResult Get(int id, [FromQuery] CandidateSearch search, [FromServices] IGetCandidatesQuery query)
        {
            search.JobPositionId = id;
            return Ok(_handler.ExecuteQuery(query, search));
        }
        [HttpPost("{pid}/candidates/{aid}")]
        [Authorize]
        public IActionResult Post(int pid, int aid, [FromBody] ChooseCandidateDto dto, [FromServices] IChooseCandidateCommand command)
        {
            dto.JobPositionId = pid;
            dto.JobApplicationId = aid;
            _handler.ExecuteCommand(command, dto);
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
    }
}

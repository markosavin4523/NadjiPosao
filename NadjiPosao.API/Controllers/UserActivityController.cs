using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NadjiPosao.Application.DTO.Response;
using NadjiPosao.Application.DTO.Search;
using NadjiPosao.Application.Queries.AdminQueries;
using NadjiPosao.Implementation;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace NadjiPosao.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserActivityController : ControllerBase
    {
        private UseCaseHandler _handler;

        public UserActivityController(UseCaseHandler handler)
        {
            _handler = handler;
        }
        [HttpGet]
        [Authorize]
        public IActionResult Get([FromServices] IGetUserActivityQuery query,[FromQuery] UserActivitySearch search)
        {
            return Ok(_handler.ExecuteQuery(query, search));
        }

        
    }
}

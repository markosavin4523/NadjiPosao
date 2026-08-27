//using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NadjiPosao.Application.DTO.Search;
using NadjiPosao.Application.Queries;
using NadjiPosao.Domain;
using NadjiPosao.Implementation;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace NadjiPosao.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CityController : ControllerBase
    {
        private UseCaseHandler _handler;

        public CityController(UseCaseHandler handler)
        {
            _handler = handler;
        }
      
        [HttpGet]
      
        public IActionResult Get([FromServices] IGetCitiesQuery query,
                                 [FromQuery] CitySearch search)
        {
            return Ok(_handler.ExecuteQuery(query, search));
        }


    }
}

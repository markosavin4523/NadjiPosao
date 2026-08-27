using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NadjiPosao.Application.Queries;
using NadjiPosao.Implementation;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace NadjiPosao.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoryController : ControllerBase
    {
        private UseCaseHandler _handler;

        public CategoryController(UseCaseHandler handler)
        {
            _handler = handler;
        }

        [HttpGet]
        [Authorize]
        public IActionResult Get([FromServices] IGetRootCategoriesQuery query)
        {
            return Ok(_handler.ExecuteQuery(query, new object()));
        }

        
        [HttpGet("{id}")]
        [Authorize]
        public IActionResult Get(int id, [FromServices] IGetChildCategoriesQuery query)
        {
            return Ok(_handler.ExecuteQuery(query, id));
        }

       
    }
}

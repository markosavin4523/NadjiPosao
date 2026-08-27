using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NadjiPosao.API.DTO;
using NadjiPosao.Application;
using NadjiPosao.Application.Commands.UserCommands;
using NadjiPosao.Application.DTO.Request;
using NadjiPosao.Application.DTO.Response;
using NadjiPosao.Application.Queries.UserQueries;
using NadjiPosao.Implementation;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace NadjiPosao.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class JobApplicationController : ControllerBase
    {
        private UseCaseHandler _handler;
        public JobApplicationController(UseCaseHandler handler)
        {
            _handler = handler;
        }

        [HttpGet]
        [Authorize]
        public IActionResult Get([FromServices] IGetMyApplicationQuery query, [FromQuery] PagedSearch search)
        {
            return Ok(_handler.ExecuteQuery(query, search));
        }

    
        [HttpGet("{id}")]
        public string Get(int id)
        {
            return "value";
        }

      
        [HttpPost("{id}")]
        [Authorize]
        public IActionResult Post([FromServices] ICreateJobApplicationCommand cmd,
                                   [FromForm] CreateJobApplicationApiRequest request, int id,
                                    [FromServices] IFileStorageService fileStorage)
        {
            if (request.CvPath == null || request.CvPath.Length == 0)
            {
                return BadRequest(new { message = "CV fajl je obavezan." });
            }

        
            using var fileStream = request.CvPath.OpenReadStream();

            var uploadDto = new UploadFileDto
            {
                Content = fileStream,
                Extension = Path.GetExtension(request.CvPath.FileName).ToLower(),
                Folder = "cvs"
            };

         
            string savedCvPath = fileStorage.UploadFile(uploadDto);

            var commandRequest = new CreateJobApplicationRequest
            {
                JobPositionId = id,
                Message = request.Message,
                CvPath = savedCvPath
            };

         
            _handler.ExecuteCommand(cmd, commandRequest);

            return Created();
        }

       
        [HttpDelete("{id}")]
        [Authorize]
        public IActionResult Delete(int id, [FromServices] IDeleteJobApplicationCommand cmd)
        {
            _handler.ExecuteCommand(cmd, id);
            return NoContent();
        }
    }
}

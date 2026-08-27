namespace NadjiPosao.API.DTO
{
    public class CreateJobApplicationApiRequest
    {

        public IFormFile CvPath { get; set; }

        public string Message { get; set; }
    }
}

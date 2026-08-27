using System;
using System.Collections.Generic;
using System.Text;

namespace NadjiPosao.Application.DTO.Response
{
    public class UserActivityLogDto
    {
       
        public int Id { get; set; }

        public string Username { get; set; }
        
        public int ActorId { get; set; }

        public string UseCaseName { get; set; }

        public string UseCaseData { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}

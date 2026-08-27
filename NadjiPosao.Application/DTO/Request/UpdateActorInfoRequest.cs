using System;
using System.Collections.Generic;
using System.Text;

namespace NadjiPosao.Application.DTO.Request
{
    public  class UpdateActorInfoRequest
    {
        public string Username { get; set; }
        public string Email { get; set; }

        public string? Description { get; set; }
        public string Name { get; set; }
        public string PhoneNumber { get; set; }
        public string Address { get; set; }
        public int CityId { get; set; }

        public string FirstName { get; set; }
        public string LastName { get; set; }
        public DateTime DateOfBirth { get; set; }
    }
}

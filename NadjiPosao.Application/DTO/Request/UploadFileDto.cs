using System;
using System.Collections.Generic;
using System.Text;

namespace NadjiPosao.Application.DTO.Request
{
    public class UploadFileDto
    {
        public Stream Content { get; set; }
        public string Extension { get; set; } 
        public string Folder { get; set; }
    }
}

using NadjiPosao.Application.DTO.Request;
using System;
using System.Collections.Generic;
using System.Text;

namespace NadjiPosao.Application
{
    public interface IFileStorageService
    {
        string UploadFile(UploadFileDto dto);
    }
}

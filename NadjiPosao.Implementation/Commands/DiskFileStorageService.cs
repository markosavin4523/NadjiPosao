using NadjiPosao.Application;
using NadjiPosao.Application.DTO.Request;
using System;
using System.Collections.Generic;
using System.Text;

namespace NadjiPosao.Implementation.Commands
{
    public class DiskFileStorageService : IFileStorageService
    {
        public string UploadFile(UploadFileDto dto)
        {
            if (dto.Content == null || dto.Content.Length == 0)
                throw new ArgumentException("Fajl je prazan.");

            var newFileName = $"{Guid.NewGuid()}{dto.Extension}";

            // 2. Putanja na disku: wwwroot/cvs/
            var folderPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", dto.Folder);

            if (!Directory.Exists(folderPath))
            {
                Directory.CreateDirectory(folderPath);
            }

            var fullPath = Path.Combine(folderPath, newFileName);

            using (var stream = new FileStream(fullPath, FileMode.Create))
            {
                dto.Content.CopyTo(stream);
            }

            return Path.Combine(dto.Folder, newFileName).Replace("\\", "/");
        }
    }
   
}

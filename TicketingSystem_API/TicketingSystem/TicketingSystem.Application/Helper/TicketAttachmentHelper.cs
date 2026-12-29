using System;
using System.IO;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;

namespace TicketingSystem.Application.Helper
{
    public static class TicketAttachmentHelper
    {
        public static async Task<string?> UploadAttachmentAsync(string folderName, IFormFile? file)
        {
            if (file == null || file.Length == 0)
                return null;

            
                string folderPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", folderName);
                if (!Directory.Exists(folderPath))
                    Directory.CreateDirectory(folderPath);

                string fileName = Guid.NewGuid() + Path.GetExtension(file.FileName);
                string finalPath = Path.Combine(folderPath, fileName);

                using (var stream = new FileStream(finalPath, FileMode.Create))
                {
                    await file.CopyToAsync(stream);
                }

                return fileName;
        }
    }
}
using Microsoft.AspNetCore.Http;
using System;
using System.IO;
using System.Threading.Tasks;

namespace MES.Application.Library.Extensions
{
    public static class FileUploader
    {
        public static string GetFileExtension(IFormFile file) => Path.GetExtension(file.FileName).ToLower();

        /// <returns>New file name</returns>
        public static async Task<string> Upload(IFormFile file, string folderPath)
        {
            var fileName = Guid.NewGuid().ToString();
            var path = Path.Combine(folderPath, fileName);

            if (!Directory.Exists(folderPath))
                Directory.CreateDirectory(folderPath);

            using var stream = new FileStream(path, FileMode.Create);
            await file.CopyToAsync(stream);

            return fileName;
        }

        public static async Task Upload(IFormFile file, string folderPath, string nameToSave)
        {
            var path = Path.Combine(folderPath, nameToSave);

            if (!Directory.Exists(folderPath))
                Directory.CreateDirectory(folderPath);

            using var stream = new FileStream(path, FileMode.Create);
            await file.CopyToAsync(stream);
        }
    }
}

using Microsoft.AspNetCore.Http;
using System.IO;
using System.Threading.Tasks;

namespace MES.Application.Library.Extensions
{
    public static class FileUploader
    {
        /// <returns>New file name</returns>
        public static async Task<string> Upload(IFormFile file, string folderPath)
        {
            var fileName = Path.GetRandomFileName() + Path.GetExtension(file.FileName).ToLower();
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

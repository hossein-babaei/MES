namespace MES.Infra.Data.MongoClient.Models
{
    public class LogDetailFormFile
    {
        public LogDetailFormFile(string fileName, long fileSize, string contentType)
        {
            FileName = fileName;
            FileSize = fileSize;
            ContentType = contentType;
        }

        public string FileName { get; set; }
        public long FileSize { get; set; }
        public string ContentType { get; set; }      
    }
}

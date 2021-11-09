namespace MES.Application.Library.EmailHelper.Models
{
    public class EmailAttachment
    {
        public string Path { get; set; }
        public string FileName { get; set; }
        public string Extension { get; set; }
        public bool IsNameWithExtension { get; set; }
    }
}

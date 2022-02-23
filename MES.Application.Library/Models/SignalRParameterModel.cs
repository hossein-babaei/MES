namespace MES.Application.Library.Models
{
    public class AddMonitorItemModel
    {
        public string Id { get; set; }
        public string UserId { get; set; }
        public string SessionId { get; set; }
        public string Avatar { get; set; }
        public string Fullname { get; set; }
        public string Date { get; set; }
        public string Path { get; set; }
        public string FunctionName { get; set; }
        public string IpAddress { get; set; }
        public string DeviceName { get; set; }
        public int ItemCount { get; set; }
    }
}

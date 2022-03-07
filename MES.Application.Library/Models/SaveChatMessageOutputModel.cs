namespace MES.Application.Library.Models
{
    public class SaveChatMessageOutputModel
    {
        public string RoomId { get; set; }
        public bool IsRead { get; set; }
        public string MessageRowId { get; set; }
    }
}

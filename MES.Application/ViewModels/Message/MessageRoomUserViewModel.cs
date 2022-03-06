using System;

namespace MES.Application.ViewModels.Message
{
    public class MessageRoomUserViewModel
    {
        public long Id { get; set; }
        public DateTime ValidFrom { get; set; }
        public DateTime? ValidTo { get; set; }
        public long MessageRoomId { get; set; }
        public string UserId { get; set; }
        public string RowId { get; set; }
    }
}

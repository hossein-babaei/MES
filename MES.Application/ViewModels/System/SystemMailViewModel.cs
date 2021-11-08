using System;

namespace MES.Application.ViewModels.System
{
    public class SystemMailViewModel
    {
        public long Id { get; set; }
        public DateTime SendDateTime { get; set; }
        public string Attachment { get; set; }
        public string Route { get; set; }
        public string Subject { get; set; }
        public string MailContent { get; set; }
        public string ReceiverAddress { get; set; }
        public string SenderUserId { get; set; }
        public string RowId { get; set; }
    }
}

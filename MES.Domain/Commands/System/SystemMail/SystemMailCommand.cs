using MES.Domain.Core.Commands;

namespace MES.Domain.Commands.System.SystemMail
{
    public class SystemMailCommand : Command
    {
        public long Id { get; set; }
        public string Attachment { get; set; }
        public string Route { get; set; }
        public string Subject { get; set; }
        public string MailContent { get; set; }
        public string ReceiverAddress { get; set; }
        public string SenderUserId { get; set; }
    }
}

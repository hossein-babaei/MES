using MES.Domain.Core.Commands;

namespace MES.Domain.Commands.SupportTicketing.SupportTicketingRoom.Custom
{
    public class SaveNewTicketCommand : Command
    {
        public string Subject { get; set; }
        public long SupportTicketingTypeId { get; set; }
        public long SubModuleId { get; set; }
        public long FunctionId { get; set; }
        public string Content { get; set; }
        public long SuppoorterId { get; set; }
        public string UserId { get; set; }
        public string RoomRowId { get; set; }
        public string AttachmentName { get; set; }
        public string AttachmentRealName { get; set; }
    }
}

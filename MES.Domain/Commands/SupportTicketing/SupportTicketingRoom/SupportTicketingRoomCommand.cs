using MES.Application.Library.Enums;
using MES.Domain.Core.Commands;
using System;

namespace MES.Domain.Commands.SupportTicketing.SupportTicketingRoom
{
    public class SupportTicketingRoomCommand : Command
    {
        public long Id { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public string TicketCode { get; set; }
        public string Subject { get; set; }
        public SupportTicketingStatus Status { get; set; }
        public string StartedByUserId { get; set; }
        public string EndedByUserId { get; set; }
        public long SupporterId { get; set; }
        public long SupportTicketingTypeId { get; set; }
        public long SubModuleId { get; set; }
        public long FunctionId { get; set; }
    }
}

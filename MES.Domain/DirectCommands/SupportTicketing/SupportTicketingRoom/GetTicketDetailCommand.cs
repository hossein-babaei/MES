using MES.Application.Library.Enums;
using System;
using System.Collections.Generic;

namespace MES.Domain.DirectCommands.SupportTicketing.SupportTicketingRoom
{
    public class GetTicketDetailCommand
    {
        public long Id { get; set; }
        public string RowId { get; set; }
        public string TicketCode { get; set; }
        public string Subject { get; set; }
        public SupportTicketingStatus Status { get; set; }
        public string StartedByUserId { get; set; }
        public long SupporterId { get; set; }
        public long SupportTicketingTypeId { get; set; }
        public string SupportTicketingTypeTitle { get; set; }
        public string FunctionName { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }
}

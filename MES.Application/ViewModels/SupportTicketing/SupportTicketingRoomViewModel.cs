using MES.Application.Library.Enums;
using System;

namespace MES.Application.ViewModels.SupportTicketing
{
    public class SupportTicketingRoomViewModel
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
        public string RowId { get; set; }
    }
}

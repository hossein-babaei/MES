using MES.Application.Library.Enums;
using System;

namespace MES.Domain.Views
{
    public class UserSupportTicketingListView
    {
        public long Id { get; set; }
        public string RowId { get; set; }
        public string TicketCode { get; set; }
        public string Subject { get; set; }
        public SupportTicketingStatus Status { get; set; }
        public string SupporterNickName { get; set; }
        public long SupportTicketingTypeId { get; set; }
        public string SupportTicketingTypeTitle { get; set; }
        public string SubModuleName { get; set; }
        public string FunctionName { get; set; }
        public DateTime UpdatedAt { get; set; }
        public string StartedByUserId { get; set; }
    }
}

using System;

namespace MES.Application.ViewModels.SupportTicketing
{
    public class SupportTicketingSupporterAccessViewModel
    {
        public long Id { get; set; }
        public DateTime ValidFrom { get; set; }
        public DateTime? ValidTo { get; set; }
        public long SupporterId { get; set; }
        public long SubModuleId { get; set; }
        public long FunctionId { get; set; }
        public string RowId { get; set; }
    }
}

using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace MES.Application.SearchModels
{
    public class SupportTicketingSupporterAccessSearchModel
    {
        public long Id { get; set; }
        public DateTime ValidFrom { get; set; } = DateTime.Now;
        public DateTime? ValidTo { get; set; }

        [ForeignKey(nameof(SupportTicketingSupporter))]
        public long SupporterId { get; set; }
        public SupportTicketingSupporterSearchModel SupportTicketingSupporter { get; set; }

        [ForeignKey(nameof(SystemSubModule))]
        public long SubModuleId { get; set; }
        public SystemSubModuleSearchModel SystemSubModule { get; set; }

        [ForeignKey(nameof(SystemFunction))]
        public long FunctionId { get; set; }
        public SystemFunctionSearchModel SystemFunction { get; set; }
    }
}

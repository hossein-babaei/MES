using MES.Application.Library.Attributes;
using System;

namespace MES.Application.SearchModels
{
    [SearchModelPath("/SupportTicketing/Supporters", "")]
    public class SupportTicketingSupporterSearchModel
    {
        [SelectedByDefaultForSearch]
        public string FullName { get; set; }
        public string NickName { get; set; }
        public DateTime ValidFrom { get; set; } = DateTime.Now;
        public DateTime? ValidTo { get; set; }
    }
}

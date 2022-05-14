using MES.Application.Library.Attributes;
using System;

namespace MES.Application.SearchModels
{

    [SearchModelPath("/SupportTicketing/TypeManagement_Search", "")]
    public class SupportTicketingTypeSearchModel
    {
        [SelectedByDefaultForSearch]
        public string Title { get; set; }
        public string DefaultMessage { get; set; }
        public int CloseTicketAfterHours { get; set; }
        public DateTime ValidFrom { get; set; }
    }
}

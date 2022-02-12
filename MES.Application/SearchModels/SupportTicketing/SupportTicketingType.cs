using System;
using System.Collections.Generic;

namespace MES.Application.SearchModels
{
    public class SupportTicketingTypeSearchModel
    {
        public long Id { get; set; }
        public string Title { get; set; }
        public string DefaultMessage { get; set; }
        public int CloseTicketAfterHours { get; set; }
        public DateTime ValidFrom { get; set; } = DateTime.Now;
        public DateTime? ValidTo { get; set; }

        public ICollection<SupportTicketingRoomSearchModel> SupportTicketingRooms_SupportTicketingTypeId { get; set; }
    }
}

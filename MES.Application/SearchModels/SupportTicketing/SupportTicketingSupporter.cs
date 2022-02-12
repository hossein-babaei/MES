using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace MES.Application.SearchModels
{
    public class SupportTicketingSupporterSearchModel
    {
        public long Id { get; set; }
        public string NickName { get; set; }
        public DateTime ValidFrom { get; set; } = DateTime.Now;
        public DateTime? ValidTo { get; set; }

        [ForeignKey(nameof(ApplicationUser))]
        public string UserId { get; set; }
        public ApplicationUserSearchModel ApplicationUser { get; set; }

        public ICollection<SupportTicketingRoomSearchModel> SupportTicketingRooms_SupporterId { get; set; }

        public ICollection<SupportTicketingSupporterAccessSearchModel> SupportTicketingSupporterAccesses_SupporterId { get; set; }
    }
}

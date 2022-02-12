using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace MES.Application.SearchModels.System
{
    public class SystemMailSearchModel
    {
        public long Id { get; set; }
        public string Subject { get; set; }
        public string MailContent { get; set; }
        public DateTime SendDateTime { get; set; }
        public string Attachment { get; set; }
        public string Route { get; set; }

        [ForeignKey(nameof(ApplicationUser))]
        public string SenderUserId { get; set; }
        public ApplicationUserSearchModel ApplicationUser { get; set; }

        public ICollection<SystemMailReceiversSearchModel> SystemMailReceivers_SystemMailId { get; set; }
    }
}

using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace MES.Application.SearchModels
{
    public class SystemHelpSearchModel
    {
        public long Id { get; set; }
        public string Content { get; set; }
        public DateTime ValidFrom { get; set; } = DateTime.Now;
        public DateTime? ValidTo { get; set; }

        [ForeignKey(nameof(SystemTranslate))]
        public long SystemTranslateId { get; set; }
        public SystemTranslateSearchModel SystemTranslate { get; set; }

        [ForeignKey(nameof(ApplicationUser))]
        public string UserId { get; set; }
        public ApplicationUserSearchModel ApplicationUser { get; set; }
    }
}

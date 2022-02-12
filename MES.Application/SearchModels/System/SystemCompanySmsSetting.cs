using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace MES.Application.SearchModels.System
{
    public class SystemCompanySmsSettingSearchModel
    {
        public long Id { get; set; }
        public string ProviderName { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
        public bool IsDefault { get; set; }
        public bool IsActive { get; set; }

        [ForeignKey(nameof(SystemCompany))]
        public long SystemCompanyId { get; set; }
        public SystemCompanySearchModel SystemCompany { get; set; }

        public ICollection<SystemCompanySmsTemplateSearchModel> SystemCompanySmsTemplates_SystemCompanySmsSettingId { get; set; }
    }
}

using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace MES.Application.SearchModels.System
{
    public class SystemCompanySearchModel
    {
        public long Id { get; set; }
        public string Name { get; set; }

        [ForeignKey(nameof(SystemLanguage))]
        public long LanguageId { get; set; }
        public SystemLanguageSearchModel SystemLanguage { get; set; }

        public ICollection<SystemCompanyMailSettingSearchModel> SystemCompanyMailSetting_SystemCompanyId { get; set; }
    }
}

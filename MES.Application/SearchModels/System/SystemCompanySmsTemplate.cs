using MES.Application.Library.Enums;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MES.Application.SearchModels.System
{
    public class SystemCompanySmsTemplateSearchModel
    {
        public long Id { get; set; }
        public string SmsTemplate { get; set; }
        public bool IsActive { get; set; }

        [EnumDataType(typeof(SmsTemplateType))]
        public SmsTemplateType TemplateType { get; set; }

        [ForeignKey(nameof(SystemCompanySmsSetting))]
        public long SystemCompanySmsSettingId { get; set; }
        public SystemCompanySmsSettingSearchModel SystemCompanySmsSetting { get; set; }
    }
}

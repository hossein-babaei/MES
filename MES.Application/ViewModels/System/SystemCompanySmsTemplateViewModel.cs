using MES.Application.Library.Enums;

namespace MES.Application.ViewModels.System
{
    public class SystemCompanySmsTemplateViewModel
    {
        public long Id { get; set; }
        public string SmsTemplate { get; set; }
        public bool IsActive { get; set; }
        public SmsTemplateType TemplateType { get; set; }
        public long SystemCompanySmsSettingId { get; set; }
        public string RowId { get; set; }
    }
}

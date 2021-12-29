using MES.Application.Library.Enums;
using MES.Domain.Core.Commands;

namespace MES.Domain.Commands.System.SystemCompanySmsTemplate
{
    public class SystemCompanySmsTemplateCommand : Command
    {
        public long Id { get; set; }
        public string SmsTemplate { get; set; }
        public bool IsActive { get; set; }
        public SmsTemplateType TemplateType { get; set; }
        public long SystemCompanySmsSettingId { get; set; }
    }
}

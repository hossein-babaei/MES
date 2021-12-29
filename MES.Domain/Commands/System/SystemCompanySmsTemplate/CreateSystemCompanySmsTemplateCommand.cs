using MES.Application.Library.Enums;

namespace MES.Domain.Commands.System.SystemCompanySmsTemplate
{
    public class CreateSystemCompanySmsTemplateCommand : SystemCompanySmsTemplateCommand
    {
        public CreateSystemCompanySmsTemplateCommand()
        {

        }

        public CreateSystemCompanySmsTemplateCommand(string smsTemplate, bool isActive, SmsTemplateType templateType, long systemCompanySmsSettingId)
        {
            SmsTemplate = smsTemplate;
            IsActive = isActive;
            TemplateType = templateType;
            SystemCompanySmsSettingId = systemCompanySmsSettingId;
        }
    }
}

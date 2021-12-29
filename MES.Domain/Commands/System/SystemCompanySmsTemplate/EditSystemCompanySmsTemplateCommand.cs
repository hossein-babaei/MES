using MES.Application.Library.Enums;

namespace MES.Domain.Commands.System.SystemCompanySmsTemplate
{
    public class EditSystemCompanySmsTemplateCommand : SystemCompanySmsTemplateCommand
    {
        public EditSystemCompanySmsTemplateCommand()
        {

        }

        public EditSystemCompanySmsTemplateCommand(long id, string smsTemplate, bool isActive, SmsTemplateType templateType, long systemCompanySmsSettingId)
        {
            Id = id;
            SmsTemplate = smsTemplate;
            IsActive = isActive;
            TemplateType = templateType;
            SystemCompanySmsSettingId = systemCompanySmsSettingId;
        }
    }
}

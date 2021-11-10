namespace MES.Domain.Commands.System.SystemCompanySmsTemplate
{
    public class CreateSystemCompanySmsTemplateCommand : SystemCompanySmsTemplateCommand
    {
        public CreateSystemCompanySmsTemplateCommand()
        {

        }

        public CreateSystemCompanySmsTemplateCommand(string smsTemplate, bool isActive, long systemCompanySmsSettingId)
        {
            SmsTemplate = smsTemplate;
            IsActive = isActive;
            SystemCompanySmsSettingId = systemCompanySmsSettingId;
        }
    }
}

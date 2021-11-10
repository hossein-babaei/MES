namespace MES.Domain.Commands.System.SystemCompanySmsTemplate
{
    public class EditSystemCompanySmsTemplateCommand : SystemCompanySmsTemplateCommand
    {
        public EditSystemCompanySmsTemplateCommand()
        {

        }

        public EditSystemCompanySmsTemplateCommand(long id, string smsTemplate, bool isActive, long systemCompanySmsSettingId)
        {
            Id = id;
            SmsTemplate = smsTemplate;
            IsActive = isActive;
            SystemCompanySmsSettingId = systemCompanySmsSettingId;
        }
    }
}

using MES.Application.Library.Enums;

namespace MES.Domain.Commands.System.SystemCompanyMailSetting
{
    public class EditSystemCompanyMailSettingCommand : SystemCompanyMailSettingCommand
    {
        public EditSystemCompanyMailSettingCommand()
        {

        }

        public EditSystemCompanyMailSettingCommand(long id, SystemCompanyMailType mailType, string smtpDomain, int smtpPort, string mailAddress, string userName, string password, string displayName, bool ssl, long systemCompanyId)
        {
            Id = id;
            MailType = mailType;
            SmtpDomain = smtpDomain;
            SmtpPort = smtpPort;
            MailAddress = mailAddress;
            Username = userName;
            Password = password;
            DisplayName = displayName;
            Ssl = ssl;
            SystemCompanyId = systemCompanyId;
        }
    }
}

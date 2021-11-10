using MES.Application.Library.Enums;
using MES.Domain.Core.Commands;

namespace MES.Domain.Commands.System.SystemCompanyMailSetting
{
    public class SystemCompanyMailSettingCommand : Command
    {
        public long Id { get; set; }
        public SystemCompanyMailType MailType { get; set; }
        public string SmtpDomain { get; set; }
        public int SmtpPort { get; set; }
        public string MailAddress { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
        public string DisplayName { get; set; }
        public bool Ssl { get; set; }
        public long SystemCompanyId { get; set; }
    }
}

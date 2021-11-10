using MES.Application.Library.Enums;

namespace MES.Application.ViewModels.System
{
    public class SystemCompanyMailSettingViewModel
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
        public string RowId { get; set; }
    }
}

using MES.Application.Library.Enums;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MES.Application.SearchModels.System
{
    public class SystemCompanyMailSettingSearchModel
    {
        public long Id { get; set; }

        [EnumDataType(typeof(SystemCompanyMailType))]
        public SystemCompanyMailType MailType { get; set; }
        public string SmtpDomain { get; set; }
        public int SmtpPort { get; set; }
        public string MailAddress { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
        public string DisplayName { get; set; }
        public bool Ssl { get; set; }

        [ForeignKey(nameof(SystemCompany))]
        public long SystemCompanyId { get; set; }
        public SystemCompanySearchModel SystemCompany { get; set; }
    }
}

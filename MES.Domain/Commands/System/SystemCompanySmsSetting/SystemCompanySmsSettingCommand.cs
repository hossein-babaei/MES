using MES.Domain.Core.Commands;

namespace MES.Domain.Commands.System.SystemCompanySmsSetting
{
    public class SystemCompanySmsSettingCommand : Command
    {
        public long Id { get; set; }
        public string ProviderName { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
        public bool IsDefault { get; set; }
        public bool IsActive { get; set; }
        public long SystemCompanyId { get; set; }
    }
}

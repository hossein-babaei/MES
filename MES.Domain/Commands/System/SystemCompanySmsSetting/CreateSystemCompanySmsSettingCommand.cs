namespace MES.Domain.Commands.System.SystemCompanySmsSetting
{
    public class CreateSystemCompanySmsSettingCommand : SystemCompanySmsSettingCommand
    {
        public CreateSystemCompanySmsSettingCommand()
        {

        }

        public CreateSystemCompanySmsSettingCommand(string providerName, string username, string password, bool isDefault, bool isActive, long systemCompanyId)
        {
            ProviderName = providerName;
            Username = username;
            Password = password;
            IsDefault = isDefault;
            IsActive = isActive;
            SystemCompanyId = systemCompanyId;
        }
    }
}

namespace MES.Domain.Commands.System.SystemCompanySmsSetting
{
    public class EditSystemCompanySmsSettingCommand : SystemCompanySmsSettingCommand
    {
        public EditSystemCompanySmsSettingCommand()
        {

        }

        public EditSystemCompanySmsSettingCommand(long id, string providerName, string username, string password, bool isDefault, bool isActive, long systemCompanyId)
        {
            Id = id;
            ProviderName = providerName;
            Username = username;
            Password = password;
            IsDefault = isDefault;
            IsActive = isActive;
            SystemCompanyId = systemCompanyId;
        }
    }
}

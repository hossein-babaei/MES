namespace MES.Domain.Commands.System.SystemCompanyMailSetting
{
    public class DeleteSystemCompanyMailSettingCommand : SystemCompanyMailSettingCommand
    {
        public DeleteSystemCompanyMailSettingCommand()
        {

        }

        public DeleteSystemCompanyMailSettingCommand(long id)
        {
            Id = id;
        }
    }
}

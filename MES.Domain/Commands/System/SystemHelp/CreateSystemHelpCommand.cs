namespace MES.Domain.Commands.System.SystemHelp
{
    public class CreateSystemHelpCommand : SystemHelpCommand
    {
        public CreateSystemHelpCommand()
        {
        }

        public CreateSystemHelpCommand(string content, long systemTranslateId, string userId)
        {
            Content = content;
            SystemTranslateId = systemTranslateId;
            UserId = userId;
        }
    }
}

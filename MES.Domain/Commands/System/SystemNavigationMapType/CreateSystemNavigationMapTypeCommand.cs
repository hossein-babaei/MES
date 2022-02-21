namespace MES.Domain.Commands.System.SystemNavigationMapType
{
    public class CreateSystemNavigationMapTypeCommand : SystemNavigationMapTypeCommand
    {
        public CreateSystemNavigationMapTypeCommand()
        {

        }

        public CreateSystemNavigationMapTypeCommand(string title, bool isSystemic)
        {
            Title = title;
            IsSystemic = isSystemic;
        }
    }
}

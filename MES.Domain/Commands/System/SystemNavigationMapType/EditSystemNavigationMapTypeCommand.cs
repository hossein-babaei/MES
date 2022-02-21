namespace MES.Domain.Commands.System.SystemNavigationMapType
{
    public class EditSystemNavigationMapTypeCommand : SystemNavigationMapTypeCommand
    {
        public EditSystemNavigationMapTypeCommand()
        {

        }

        public EditSystemNavigationMapTypeCommand(long id, string title, bool isSystemic)
        {
            Id = id;
            Title = title;
            IsSystemic = isSystemic;
        }
    }
}

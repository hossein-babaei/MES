namespace MES.Domain.Commands.System.SystemNavigationMapType
{
    public class DeleteSystemNavigationMapTypeCommand : SystemNavigationMapTypeCommand
    {
        public DeleteSystemNavigationMapTypeCommand()
        {

        }

        public DeleteSystemNavigationMapTypeCommand(long id)
        {
            Id = id;
        }
    }
}

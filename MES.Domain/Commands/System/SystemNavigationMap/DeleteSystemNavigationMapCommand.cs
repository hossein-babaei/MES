namespace MES.Domain.Commands.System.SystemNavigationMap
{
    public class DeleteSystemNavigationMapCommand : SystemNavigationMapCommand
    {
        public DeleteSystemNavigationMapCommand()
        {

        }

        public DeleteSystemNavigationMapCommand(long id)
        {
            Id = id;
        }
    }
}

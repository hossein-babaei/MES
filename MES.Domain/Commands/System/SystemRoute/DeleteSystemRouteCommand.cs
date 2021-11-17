namespace MES.Domain.Commands.System.SystemRoute
{
    public class DeleteSystemRouteCommand : SystemRouteCommand
    {
        public DeleteSystemRouteCommand()
        {

        }

        public DeleteSystemRouteCommand(long id)
        {
            Id = id;
        }
    }
}

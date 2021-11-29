namespace MES.Domain.Commands.System.SystemUser
{
    public class DeleteSystemUserCommand : SystemUserCommand
    {
        public DeleteSystemUserCommand()
        {

        }

        public DeleteSystemUserCommand(string id)
        {
            Id = id;
        }
    }
}

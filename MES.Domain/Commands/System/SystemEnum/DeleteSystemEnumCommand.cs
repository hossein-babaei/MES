namespace MES.Domain.Commands.System.SystemEnum
{
    public class DeleteSystemEnumCommand : SystemEnumCommand
    {
        public DeleteSystemEnumCommand()
        {

        }

        public DeleteSystemEnumCommand(long id, string name)
        {
            Id = id;
            Name = name;
        }
    }
}

namespace MES.Domain.Commands.System.SystemEnum
{
    public class EditSystemEnumCommand : SystemEnumCommand
    {
        public EditSystemEnumCommand()
        {

        }

        public EditSystemEnumCommand(long id, string name)
        {
            Id = id;
            Name = name;
        }
    }
}

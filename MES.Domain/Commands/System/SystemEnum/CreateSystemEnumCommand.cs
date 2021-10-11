namespace MES.Domain.Commands.System.SystemEnum
{
    public class CreateSystemEnumCommand : SystemEnumCommand
    {
        public CreateSystemEnumCommand()
        {

        }

        public CreateSystemEnumCommand(string name)
        {
            Id = 0;
            Name = name;
        }
    }
}

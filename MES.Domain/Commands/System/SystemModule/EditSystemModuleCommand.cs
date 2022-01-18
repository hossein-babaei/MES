namespace MES.Domain.Commands.System.SystemModule
{
    public class EditSystemModuleCommand : SystemModuleCommand
    {
        public EditSystemModuleCommand()
        {

        }

        public EditSystemModuleCommand(long id, string name, string shortName, string code)
        {
            Id = id;
            Name = name;
            ShortName = shortName;
            Code = code;
        }
    }
}

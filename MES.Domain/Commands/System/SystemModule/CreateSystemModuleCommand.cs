namespace MES.Domain.Commands.System.SystemModule
{
    public class CreateSystemModuleCommand : SystemModuleCommand
    {
        public CreateSystemModuleCommand()
        {

        }

        public CreateSystemModuleCommand(string name, string shortName, string code)
        {
            Name = name;
            ShortName = shortName;
            Code = code;
        }
    }
}

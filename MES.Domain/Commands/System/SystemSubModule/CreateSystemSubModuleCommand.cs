namespace MES.Domain.Commands.System.SystemSubModule
{
    public class CreateSystemSubModuleCommand : SystemSubModuleCommand
    {
        public CreateSystemSubModuleCommand()
        {

        }

        public CreateSystemSubModuleCommand(string name, string shortName, string code, string note, long moduleId)
        {
            Name = name;
            ShortName = shortName;
            Code = code;
            Note = note;
            ModuleId = moduleId;
        }
    }
}

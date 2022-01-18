namespace MES.Domain.Commands.System.SystemSubModule
{
    public class EditSystemSubModuleCommand : SystemSubModuleCommand
    {
        public EditSystemSubModuleCommand()
        {

        }

        public EditSystemSubModuleCommand(long id, string name, string shortName, string code, string note, long moduleId)
        {
            Id = id;
            Name = name;
            ShortName = shortName;
            Code = code;
            Note = note;
            ModuleId = moduleId;
        }
    }
}

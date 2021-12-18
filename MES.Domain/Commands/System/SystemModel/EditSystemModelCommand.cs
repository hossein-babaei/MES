namespace MES.Domain.Commands.System.SystemModel
{
    public class EditSystemModelCommand : SystemModelCommand
    {
        public EditSystemModelCommand()
        {

        }

        public EditSystemModelCommand(long id, string name, string path, string nameSpace, bool isSystemic, string defaultSelectedProperty)
        {
            Id = id;
            Name = name;
            Path = path;
            Namespace = nameSpace;
            IsSystemic = isSystemic;
            DefaultSelectedProperty = defaultSelectedProperty;
        }
    }
}

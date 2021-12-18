namespace MES.Domain.Commands.System.SystemModel
{
    public class CreateSystemModelCommand : SystemModelCommand 
    {
        public CreateSystemModelCommand()
        {

        }

        public CreateSystemModelCommand(string name, string path, string nameSpace, bool isSystemic, string defaultSelectedProperty)
        {
            Name = name;
            Path = path;
            Namespace = nameSpace;
            IsSystemic = isSystemic;
            DefaultSelectedProperty = defaultSelectedProperty;
        }
    }
}

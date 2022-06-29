namespace MES.Domain.Commands.System.SystemSearchModel
{
    public class CreateSystemSearchModelCommand : SystemSearchModelCommand 
    {
        public CreateSystemSearchModelCommand()
        {

        }

        public CreateSystemSearchModelCommand(string name, string path, string nameSpace, string searchPath, string autoCompletePath, string defaultSelectedProperty, string relatedDomainModelName)
        {
            Name = name;
            Path = path;
            Namespace = nameSpace;
            SearchPath = searchPath;
            AutoCompletePath = autoCompletePath;
            DefaultSelectedProperty = defaultSelectedProperty;
            RelatedDomainModelName = relatedDomainModelName;
        }
    }
}

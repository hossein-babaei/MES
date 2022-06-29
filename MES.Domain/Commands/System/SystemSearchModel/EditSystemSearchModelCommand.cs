namespace MES.Domain.Commands.System.SystemSearchModel
{
    public class EditSystemSearchModelCommand : SystemSearchModelCommand
    {
        public EditSystemSearchModelCommand()
        {

        }

        public EditSystemSearchModelCommand(long id, string name, string path, string nameSpace, string searchPath, string autoCompletePath, string defaultSelectedProperty, string relatedDomainModelName)
        {
            Id = id;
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

using MES.Application.Library.Enums;

namespace MES.Domain.Commands.System.SystemModelProperty
{
    public class CreateSystemModelPropertyCommand : SystemModelPropertyCommand
    {
        public CreateSystemModelPropertyCommand()
        {

        }

        public CreateSystemModelPropertyCommand(string type, string name, SystemModelPropertyRelationType relationType, bool searchVisibility, long systemModelId, string searchQuery)
        {
            Type = type;
            Name = name;
            RelationType = relationType;
            SearchVisibility = searchVisibility;
            SystemModelId = systemModelId;
            SearchQuery = searchQuery;
        }
    }
}

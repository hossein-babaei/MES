using MES.Application.Library.Enums;

namespace MES.Domain.Commands.System.SystemModelProperty
{
    public class EditSystemModelPropertyCommand : SystemModelPropertyCommand
    {
        public EditSystemModelPropertyCommand()
        {

        }

        public EditSystemModelPropertyCommand(long id, string type, string name, SystemModelPropertyRelationType relationType, bool searchVisibility, long systemModelId, string searchQuery)
        {
            Id = id;
            Type = type;
            Name = name;
            RelationType = relationType;
            SearchVisibility = searchVisibility;
            SystemModelId = systemModelId;
            SearchQuery = searchQuery;
        }
    }
}

using MES.Application.Library.Enums;

namespace MES.Domain.Commands.System.SystemSearchModelProperty
{
    public class EditSystemSearchModelPropertyCommand : SystemSearchModelPropertyCommand
    {
        public EditSystemSearchModelPropertyCommand()
        {

        }

        public EditSystemSearchModelPropertyCommand(long id, string type, string name, SystemModelPropertyRelationType relationType, bool autoCompleteStatus, long systemSearchModelId)
        {
            Id = id;
            Type = type;
            Name = name;
            RelationType = relationType;
            AutoCompleteStatus = autoCompleteStatus;
            SystemSearchModelId = systemSearchModelId;
        }
    }
}

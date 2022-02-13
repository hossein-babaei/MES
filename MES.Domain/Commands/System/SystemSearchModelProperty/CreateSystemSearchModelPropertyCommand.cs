using MES.Application.Library.Enums;

namespace MES.Domain.Commands.System.SystemSearchModelProperty
{
    public class CreateSystemSearchModelPropertyCommand : SystemSearchModelPropertyCommand
    {
        public CreateSystemSearchModelPropertyCommand()
        {

        }

        public CreateSystemSearchModelPropertyCommand(string type, string name, SystemModelPropertyRelationType relationType, bool autoCompleteStatus, long systemSearchModelId)
        {
            Type = type;
            Name = name;
            RelationType = relationType;
            AutoCompleteStatus = autoCompleteStatus;
            SystemSearchModelId = systemSearchModelId;
        }
    }
}

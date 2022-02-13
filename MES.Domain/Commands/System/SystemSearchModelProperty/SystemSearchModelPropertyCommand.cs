using MES.Application.Library.Enums;
using MES.Domain.Core.Commands;

namespace MES.Domain.Commands.System.SystemSearchModelProperty
{
    public class SystemSearchModelPropertyCommand : Command
    {
        public long Id { get; set; }
        public string Type { get; set; }
        public string Name { get; set; }
        public SystemModelPropertyRelationType RelationType { get; set; }
        public bool AutoCompleteStatus { get; set; }
        public long SystemSearchModelId { get; set; }
    }
}

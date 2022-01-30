using MES.Application.Library.Enums;
using MES.Domain.Core.Commands;

namespace MES.Domain.Commands.System.SystemModelProperty
{
    public class SystemModelPropertyCommand : Command
    {
        public long Id { get; set; }
        public string Type { get; set; }
        public string Name { get; set; }
        public SystemModelPropertyRelationType RelationType { get; set; }
        public bool SearchVisibility { get; set; } = false;
        public long SystemModelId { get; set; }
        public string SearchQuery { get; set; }
    }
}

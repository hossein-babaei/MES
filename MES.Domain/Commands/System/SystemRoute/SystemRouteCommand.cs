using MES.Application.Library.Enums;
using MES.Domain.Core.Commands;

namespace MES.Domain.Commands.System.SystemRoute
{
    public class SystemRouteCommand : Command
    {
        public long Id { get; set; }
        public string ControllerName { get; set; }
        public string ActionName { get; set; }
        public string QueryString { get; set; }
        public string DisplayName { get; set; }
        public SystemRouteTypes Type { get; set; } = SystemRouteTypes.Other;
        public long? FunctionId { get; set; }
        public long? SystemTranslateId { get; set; }
        public string RowId { get; set; }
    }
}

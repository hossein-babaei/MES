using MES.Application.Library.Enums;
using MES.Domain.Core.Commands;

namespace MES.Domain.Commands.System.SystemNavigationMap.Custom
{
    public class CreateSystemNavigationMapCustomCommand : Command
    {
        public string Title { get; set; }
        public string TranslatedTitle { get; set; }
        public NavigationMapTypes Type { get; set; }
        public string Url { get; set; }
        public int Sequence { get; set; }
        public long ParentId { get; set; }
        public long TypeId { get; set; }
        public long? FunctionId { get; set; }
        public string Icon { get; set; }
        public SystemRouteTypes FunctionRouteType { get; set; }
        public string FunctionRouteQueryString { get; set; }
        public string FunctionRouteRowId { get; set; }
        public bool IsChild { get; set; }
        public string Culture { get; set; }
    }
}

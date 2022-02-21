using MES.Application.Library.Enums;
using MES.Domain.Core.Commands;
using Microsoft.EntityFrameworkCore;

namespace MES.Domain.Commands.System.SystemNavigationMap
{
    public class SystemNavigationMapCommand : Command
    {
        public long Id { get; set; }
        public string Title { get; set; }
        public NavigationMapTypes Type { get; set; }
        public string Url { get; set; }
        public int Sequence { get; set; }
        public string Icon { get; set; }
        public long ParentId { get; set; }
        public bool IsChild { get; set; }
        public HierarchyId TreeId { get; set; }
        public long TypeId { get; set; }
        public long? FunctionId { get; set; }
        public long? RouteId { get; set; }
    }
}

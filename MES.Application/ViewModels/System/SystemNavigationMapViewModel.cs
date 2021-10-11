using MES.Application.Library.Enums;
using Microsoft.EntityFrameworkCore;

namespace MES.Application.ViewModels.System
{
    public class SystemNavigationMapViewModel
    {
        public long Id { get; set; }
        public string Title { get; set; }
        public NavigationMapTypes Type { get; set; } = NavigationMapTypes.Function;
        public string Url { get; set; }
        public int Sequence { get; set; } = 1;
        public string Icon { get; set; }
        public long ParentId { get; set; } = 0;
        public bool IsChild { get; set; }
        public HierarchyId TreeId { get; set; } //re-factor
        public long TypeId { get; set; }
        public long? FunctionId { get; set; }
        public long? RouteId { get; set; }
        public string RowId { get; set; }
    }
}

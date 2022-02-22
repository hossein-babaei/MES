using MES.Application.Library.Enums;

namespace MES.Application.Web.Security.Models
{
    public class SidebarNavigationMapViewModel
    {
        public long Id { get; set; }
        public string RowId { get; set; }
        public string Title { get; set; }
        public NavigationMapTypes Type { get; set; }
        public string Url { get; set; }
        public int Sequence { get; set; } = 1;
        public string Icon { get; set; }
        public long ParentId { get; set; }
        public bool IsChild { get; set; }
        public long? RouteId { get; set; }
    }
}

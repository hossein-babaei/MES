using MES.Application.Library.Enums;

namespace MES.Domain.DirectCommands.System.SystemNavigationMap
{
    public class NavigationMapSearchDataCommand
    {
        public long Id { get; set; }
        public string RowId { get; set; }
        public string Title { get; set; }
        public NavigationMapTypes Type { get; set; }
        public string Url { get; set; }
        public int Sequence { get; set; }
        public string Icon { get; set; }
        public long ParentId { get; set; }

        public NavigationMapSearchParent Parent { get; set; }
    }

    public class NavigationMapSearchParent
    {
        public long Id { get; set; }
        public string Title { get; set; }
        public string Icon { get; set; }
    }
}

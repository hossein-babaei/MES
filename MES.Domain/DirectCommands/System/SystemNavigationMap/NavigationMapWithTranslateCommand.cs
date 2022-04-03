using MES.Application.Library.Enums;

namespace MES.Domain.DirectCommands.System.SystemNavigationMap
{
    public class NavigationMapWithTranslateCommand
    {
        public long Id { get; set; }
        public string RowId { get; set; }
        public string Title { get; set; }
        public string TranslatedTitle { get; set; }
        public NavigationMapTypes Type { get; set; }
        public string Url { get; set; }
        public int Sequence { get; set; }
        public string Icon { get; set; }
        public long ParentId { get; set; }
        public string TreeId { get; set; }
        public bool IsVisible { get; set; }
        public bool IsExpanded { get; set; }
        public int LevelNo { get; set; }
        public bool HasChild { get; set; }
        public int ChildCount { get; set; }
    }
}

namespace MES.Domain.DirectCommands.System.SystemFunction
{
    public class SupporterFunctionTreeCommand
    {
        public long Id { get; set; }
        public string RowId { get; set; }
        public string Code { get; set; }
        public string Title { get; set; }
        public string TranslatedTitle { get; set; }
        public long ParentId { get; set; }

        public bool IsChecked { get; set; }
        public bool IsVisible { get; set; }
        public bool IsExpanded { get; set; }
        public int LevelNo { get; set; }
        public bool HasChild { get; set; }
        public int ChildCount { get; set; }
        public string TreeId { get; set; }
    }
}

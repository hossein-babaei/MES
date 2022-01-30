using MES.Application.Library.Enums;

namespace MES.Application.ViewModels.System
{
    public class SystemModelPropertyViewModel
    {
        public long Id { get; set; }
        public string Type { get; set; }
        public string Name { get; set; }
        public SystemModelPropertyRelationType RelationType { get; set; } = SystemModelPropertyRelationType.None;
        public bool SearchVisibility { get; set; } = false;
        public long SystemModelId { get; set; }
        public string SearchQuery { get; set; }
        public string RowId { get; set; }
    }
}

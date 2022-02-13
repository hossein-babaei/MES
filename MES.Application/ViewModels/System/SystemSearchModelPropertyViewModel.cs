using MES.Application.Library.Enums;

namespace MES.Application.ViewModels.System
{
    public class SystemSearchModelPropertyViewModel
    {
        public long Id { get; set; }
        public string Type { get; set; }
        public string Name { get; set; }
        public SystemModelPropertyRelationType RelationType { get; set; } = SystemModelPropertyRelationType.None;
        public bool AutoCompleteStatus { get; set; } = false;
        public long SystemSearchModelId { get; set; }
        public string RowId { get; set; }
    }
}

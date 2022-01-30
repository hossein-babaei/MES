using MES.Application.Library.Enums;

namespace MES.Application.Library.Models
{
    public class SystemModelPropertyForCacheModel
    {
        public long Id { get; set; }
        public string Type { get; set; }
        public string Name { get; set; }
        public SystemModelPropertyRelationType RelationType { get; set; }
        public bool SearchVisibility { get; set; }
        public long SystemModelId { get; set; }
        public string SearchQuery { get; set; }
        public string RowId { get; set; }
    }
}

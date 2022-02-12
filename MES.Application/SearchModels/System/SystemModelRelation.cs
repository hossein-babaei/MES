using System.ComponentModel.DataAnnotations.Schema;

namespace MES.Application.SearchModels.System
{
    public class SystemModelRelationSearchModel
    {
        public long Id { get; set; }
        public string ReferenceTable { get; set; }
        public string ReferenceColumn { get; set; }
        public string ParentTable { get; set; }
        public string ParentColumn { get; set; }
        public string SystemModelPropertyName { get; set; }

        [ForeignKey(nameof(SystemModel))]
        public long ReferenceTableId { get; set; }
        public SystemModelSearchModel SystemModel { get; set; }
    }
}

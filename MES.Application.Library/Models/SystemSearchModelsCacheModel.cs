using MES.Application.Library.Enums;
using System.Collections.Generic;

namespace MES.Application.Library.Models
{
    public class SystemSearchModelsCacheModel
    {
        public long Id { get; set; }
        public string Name { get; set; }
        public string Path { get; set; }
        public string SearchPath { get; set; }
        public string AutoCompletePath { get; set; }
        public string Namespace { get; set; }
        public string DefaultSelectedProperty { get; set; }
        public string RelatedDomainModelName { get; set; }
        public string RowId { get; set; }
        public List<SystemSearchModelPropertyCacheModel> Properties { get; set; }
    }

    public class SystemSearchModelPropertyCacheModel
    {
        public long Id { get; set; }
        public string Type { get; set; }
        public string Name { get; set; }
        public SystemModelPropertyRelationType RelationType { get; set; }
        public bool LookupStatus { get; set; }
        public bool LookupDisplayValue { get; set; }
        public long SystemSearchModelId { get; set; }
        public string RowId { get; set; }
    }
}

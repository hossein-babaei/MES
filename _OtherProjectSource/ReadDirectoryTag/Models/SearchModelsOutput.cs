using MES.Application.Library.Enums;
using System.Collections.Generic;

namespace ReadDirectoryTag.Models
{
    public class SearchModelsOutput
    {
        public string Name { get; set; }
        public string Path { get; set; }
        public string Namespace { get; set; }
        public string SearchPath { get; set; }
        public string AutoCompletePath { get; set; }
        public string DefaultSelectedProperty { get; set; }
        public string RelatedDomainModelName { get; set; }
        public List<SearchModelProperties> Properties { get; set; }
    }

    public class SearchModelRelations
    {
        public string ReferenceTable { get; set; }
        public string ReferenceColumn { get; set; }
        public string ParentTable { get; set; }
        public string ParentColumn { get; set; }
        public SystemModelPropertyRelationType ReferenceTableId { get; set; }

        public List<SearchModelProperties> Properties { get; set; }
    }

    public class SearchModelProperties
    {
        public string Type { get; set; }
        public string Name { get; set; }
        public bool LookupStatus { get; set; }
        public bool LookupDisplayValue { get; set; }
        public SystemModelPropertyRelationType RelationType { get; set; }
    }
}

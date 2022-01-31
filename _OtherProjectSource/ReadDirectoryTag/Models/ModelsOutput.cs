using MES.Application.Library.Enums;
using System.Collections.Generic;

namespace ReadDirectoryTag.Models
{
    public class ModelsOutput
    {
        public string Name { get; set; }
        public string Path { get; set; }
        public string Namespace { get; set; }
        public List<ModelProperties> Properties { get; set; }
    }

    public class ModelRelations
    {
        public string ReferenceTable { get; set; }
        public string ReferenceColumn { get; set; }
        public string ParentTable { get; set; }
        public string ParentColumn { get; set; }
        public SystemModelPropertyRelationType ReferenceTableId { get; set; }

        public List<ModelProperties> Properties { get; set; }
    }

    public class ModelProperties
    {
        public string Type { get; set; }
        public string Name { get; set; }
        public bool SearchVisibility { get; set; }
        public SystemModelPropertyRelationType RelationType { get; set; }
    }
}

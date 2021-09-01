using MES.Domain.Enums;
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

    public class ModelProperties
    {
        public string Type { get; set; }
        public string Name { get; set; }
        public SystemModelPropertyRelationType RelationType { get; set; }
    }
}

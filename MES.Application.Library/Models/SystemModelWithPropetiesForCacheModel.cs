using System.Collections.Generic;

namespace MES.Application.Library.Models
{
    public class SystemModelWithPropetiesForCacheModel
    {
        public long Id { get; set; }
        public string Name { get; set; }
        public string Path { get; set; }
        public string Namespace { get; set; }
        //public bool IsSystemic { get; set; }
        public string DefaultSelectedProperty { get; set; }
        public string RowId { get; set; }
        public List<SystemModelPropertyForCacheModel> Properties { get; set; }
    }
}

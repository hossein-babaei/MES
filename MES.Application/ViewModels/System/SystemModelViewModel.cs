using MES.Application.Library.Enums;
using System.Collections.Generic;

namespace MES.Application.ViewModels.System
{
    public class SystemModelViewModel
    {
        public long Id { get; set; }
        public string Name { get; set; }
        public string Path { get; set; }
        public string Namespace { get; set; }
        public bool IsSystemic { get; set; }
        public string DefaultSelectedProperty { get; set; }
        public string RowId { get; set; }
    }

    //Another refrence in advanced search on repository
    public class SystemModelWithPropetiesForCacheViewModel
    {
        public long Id { get; set; }
        public string Name { get; set; }
        public string Path { get; set; }
        public string Namespace { get; set; }
        public bool IsSystemic { get; set; }
        public string DefaultSelectedProperty { get; set; }
        public string RowId { get; set; }
        public List<SystemModelPropertyForCacheViewModel> Properties { get; set; }
    }

    public class SystemModelPropertyForCacheViewModel
    {
        public long Id { get; set; }
        public string Type { get; set; }
        public string Name { get; set; }
        public SystemModelPropertyRelationType RelationType { get; set; }
        public bool SearchVisibility { get; set; }
        public long SystemModelId { get; set; }
        public string RowId { get; set; }
    }
}

using System.Collections.Generic;

namespace MES.Application.SearchModels.System
{
    public class SystemSearchModelSearchModel
    {
        public long Id { get; set; }
        public string Name { get; set; }
        public string Path { get; set; }
        public string Namespace { get; set; }
        public string DefaultSelectedProperty { get; set; }
        public string SearchPath { get; set; }
        public string AutoCompletePath { get; set; }
        public ICollection<SystemSearchModelPropertySearchModel> Properties_SystemSearchModelId { get; set; }
    }
}

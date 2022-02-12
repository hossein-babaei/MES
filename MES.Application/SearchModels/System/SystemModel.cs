using MES.Application.SearchModels.System;
using System.Collections.Generic;

namespace MES.Application.SearchModels
{
    public class SystemModelSearchModel
    {
        public long Id { get; set; }
        public string Name { get; set; }
        public string Path { get; set; }
        public string Namespace { get; set; }
        public bool IsSystemic { get; set; }
        public string DefaultSelectedProperty { get; set; }

        public ICollection<SystemModelPropertySearchModel> Properties_SystemModelId { get; set; }
        public ICollection<SystemModelSearchDefaultSearchModel> SearchDefaults_SystemModelId { get; set; }
        public ICollection<SystemModelRelationSearchModel> SystemModelRelations_ReferenceTableId { get; set; }
    }
}

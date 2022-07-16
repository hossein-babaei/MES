using MES.Application.Library.Attributes;
using MES.Domain.Models.System;
using System.Collections.Generic;

namespace MES.Application.SearchModels.System
{
    [RelatedModel(nameof(SystemSearchModel))]
    [SearchModelPath("/Settings/SystemSearchModel_Search", "")]
    public class SystemSearchModelSearchModel
    {
        [LookupStatus]
        [LookupDisplayValue]
        [SelectedByDefaultForSearch]
        public string Name { get; set; }

        [LookupStatus]
        public string Path { get; set; }

        [LookupStatus]
        public string Namespace { get; set; }
        public string DefaultSelectedProperty { get; set; }
        public string SearchPath { get; set; }
        public string AutoCompletePath { get; set; }
        public ICollection<SystemSearchModelPropertySearchModel> Properties_SystemSearchModelId { get; set; }
    }
}

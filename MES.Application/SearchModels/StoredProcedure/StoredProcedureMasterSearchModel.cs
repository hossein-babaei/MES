using MES.Application.Library.Attributes;
using MES.Domain.Models.StoredProcedure;

namespace MES.Application.SearchModels.StoredProcedure
{
    [RelatedModel(nameof(StoredProcedureMaster))]
    [SearchModelPath("/Home/StoredProcedureMaster_Search", "")]
    public class StoredProcedureMasterSearchModel
    {
        [LookupStatus]
        [LookupDisplayValue]
        [SelectedByDefaultForSearch]
        public string Name { get; set; }
    }
}

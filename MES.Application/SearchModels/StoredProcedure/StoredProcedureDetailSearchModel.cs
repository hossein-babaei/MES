using MES.Application.Library.Attributes;
using MES.Domain.Models.StoredProcedure;

namespace MES.Application.SearchModels.StoredProcedure
{
    [RelatedModel(nameof(StoredProcedureDetail))]
    [SearchModelPath("/Home/StoredProcedureDetail_Search", "")]
    public class StoredProcedureDetailSearchModel
    {
        [LookupStatus]
        [LookupDisplayValue]
        [SelectedByDefaultForSearch]
        public string ParameterName { get; set; }
        public string ParameterType { get; set; }
    }
}

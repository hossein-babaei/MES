using MES.Application.Library.Attributes;

namespace MES.Application.SearchModels.System
{
    [SearchModelPath("/Report/SystemReportListParameter", "")]
    public class SystemReportListParameterSearchModel
    {
        [SelectedByDefaultForSearch]
        public string ListKey { get; set; }
        public string ListValue { get; set; }
    }
}

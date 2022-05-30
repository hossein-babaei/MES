using MES.Application.Library.Attributes;
using MES.Application.Library.Enums;

namespace MES.Application.SearchModels.System
{
    [SearchModelPath("/Report/SystemReportParameter", "")]
    public class SystemReportParameterSearchModel
    {
        [SelectedByDefaultForSearch]
        public string Title { get; set; }
        public SystemReportParameterType ParameterType { get; set; }
        public long? SystemReportListParameterId { get; set; }
    }
}

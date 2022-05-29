using MES.Application.Library.Attributes;

namespace MES.Application.SearchModels.System
{
    [SearchModelPath("/Report/SystemReportQueryData_Search", "")]
    public class SystemReportQueryDataSearchModel
    {
        [SelectedByDefaultForSearch]
        public string Title { get; set; }
        public string QueryString { get; set; }
    }
}

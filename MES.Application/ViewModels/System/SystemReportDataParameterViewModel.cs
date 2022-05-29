namespace MES.Application.ViewModels.System
{
    public class SystemReportDataParameterViewModel
    {
        public long Id { get; set; }
        public long SystemReportId { get; set; }
        public long SystemReportParameterId { get; set; }
        public string DefaultValue { get; set; }
        public string RowId { get; set; }
    }
}

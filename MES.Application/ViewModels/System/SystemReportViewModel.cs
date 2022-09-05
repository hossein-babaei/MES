using MES.Application.Library.Enums;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace MES.Application.ViewModels.System
{
    public class SystemReportViewModel
    {
        public long Id { get; set; }

        [Display(Name = "SystemReportViewModel**Title")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        [StringLength(128, MinimumLength = 2, ErrorMessage = "{0} must be between {2} and {1} characters.")]
        public string Title { get; set; }

        [Display(Name = "SystemReportViewModel**ReportType")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        public SystemReportType ReportType { get; set; }

        [Display(Name = "SystemReportViewModel**ReportDataType")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        public SystemReportDataType ReportDataType { get; set; }

        [Display(Name = "SystemReportViewModel**MaximumParameterDisplayColumn")]
        public int? MaximumParameterDisplayColumn { get; set; }

        [Display(Name = "SystemReportViewModel**SystemReportConnectionId")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        public long SystemReportConnectionId { get; set; }

        [Display(Name = "SystemReportViewModel**SystemReportQueryDataId")]
        public long? SystemReportQueryDataId { get; set; }

        [Display(Name = "SystemReportViewModel**StoredProcedureName")]
        public string StoredProcedureName { get; set; }
        public long SystemFunctionId { get; set; }
        public string RowId { get; set; }
    }

    public class SystemReportItemViewerViewModel
    {
        public long Id { get; set; }
        public string Title { get; set; }
        public SystemReportType ReportType { get; set; }
        public SystemReportDataType ReportDataType { get; set; }
        public long SystemReportConnectionId { get; set; }
        public int? MaximumParameterDisplayColumn { get; set; }
        public SystemReportConnectionViewModel SystemReportConnection { get; set; }
        public long? SystemReportQueryDataId { get; set; }
        public SystemReportQueryDataViewModel SystemReportQueryData { get; set; }
        public string StoredProcedureName { get; set; }
        public List<SystemReportDataParameterItemViewerViewModel> SystemReportDataParameters { get; set; }
        public long SystemFunctionId { get; set; }
        public string RowId { get; set; }
    }

    public class CreateSystemReportViewModel
    {
        [Display(Name = "CreateSystemReportViewModel**Title")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        [StringLength(128, MinimumLength = 2, ErrorMessage = "{0} must be between {2} and {1} characters.")]
        [RegularExpression(@"^[a-zA-Z0-9$@$!%*?&#^-_. +-]+$", ErrorMessage = "Please enter report title in english language.")]
        public string Title { get; set; }

        [Display(Name = "CreateSystemReportViewModel**ReportType")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        public SystemReportType ReportType { get; set; }

        [Display(Name = "CreateSystemReportViewModel**ReportDataType")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        public SystemReportDataType ReportDataType { get; set; }

        [Display(Name = "CreateSystemReportViewModel**MaximumParameterDisplayColumn")]
        public int? MaximumParameterDisplayColumn { get; set; }

        [Display(Name = "CreateSystemReportViewModel**SystemReportConnectionId")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        public long SystemReportConnectionId { get; set; }

        [Display(Name = "CreateSystemReportViewModel**SystemReportQueryDataId")]
        public long? SystemReportQueryDataId { get; set; }

        [Display(Name = "CreateSystemReportViewModel**StoredProcedureName")]
        public string StoredProcedureName { get; set; }
        public List<SystemReportDataParameterDetailViewModel> Parameters { get; set; }
    }

    public class EditSystemReportViewModel
    {
        public long Id { get; set; }

        [Display(Name = "EditSystemReportViewModel**Title")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        [StringLength(128, MinimumLength = 2, ErrorMessage = "{0} must be between {2} and {1} characters.")]
        [RegularExpression(@"^[a-zA-Z0-9$@$!%*?&#^-_. +-]+$", ErrorMessage = "Please enter report title in english language.")]
        public string Title { get; set; }

        [Display(Name = "EditSystemReportViewModel**ReportType")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        public SystemReportType ReportType { get; set; }

        [Display(Name = "EditSystemReportViewModel**ReportDataType")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        public SystemReportDataType ReportDataType { get; set; }

        [Display(Name = "EditSystemReportViewModel**MaximumParameterDisplayColumn")]
        public int? MaximumParameterDisplayColumn { get; set; }

        [Display(Name = "EditSystemReportViewModel**SystemReportConnectionId")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        public long SystemReportConnectionId { get; set; }

        public string SystemReportConnectionTitle { get; set; }

        [Display(Name = "EditSystemReportViewModel**SystemReportQueryDataId")]
        public long? SystemReportQueryDataId { get; set; }

        public string SystemReportQueryDataTitle { get; set; }

        [Display(Name = "EditSystemReportViewModel**StoredProcedureName")]
        public string StoredProcedureName { get; set; }

        public string RowId { get; set; }

        public List<SystemReportDataParameterDetailViewModel> Parameters { get; set; }
    }

    public class SystemReportDataParameterDetailViewModel
    {
        public string RowId { get; set; }
        public long SystemReportParameterId { get; set; }
        public string SystemReportParameterTitle { get; set; }
        public SystemReportParameterType SystemReportParameterType { get; set; }
        public string SystemReportParameterTypeTitle { get; set; }
        public int Sequence { get; set; }
        public string FilterColumn { get; set; }
        public string FilterColumnType { get; set; }
        public string DefaultValue { get; set; }
        public string LookupPlaceholder { get; set; }
        public long? SystemicValueId { get; set; }
        public bool SystemicValueVisibility { get; set; }
        public int? Row { get; set; }
        public int? Column { get; set; }
        public ReportFilterOperator FilterOperator { get; set; }
    }

    public class SystemReportManagementViewModel
    {
        public long Id { get; set; }

        [Display(Name = "SystemReportManagementViewModel**Title")]
        public string Title { get; set; }

        [Display(Name = "SystemReportManagementViewModel**ReportType")]
        public SystemReportType ReportType { get; set; }

        [Display(Name = "SystemReportManagementViewModel**ReportDataType")]
        public SystemReportDataType ReportDataType { get; set; }

        [Display(Name = "SystemReportManagementViewModel**MaximumParameterDisplayColumn")]
        public int? MaximumParameterDisplayColumn { get; set; }

        [Display(Name = "SystemReportManagementViewModel**ReportConnectionTitle")]
        public string ReportConnectionTitle { get; set; }
        public string RowId { get; set; }
    }

    public class CreateSystemReportNavigationMapViewModel
    {
        public long Id { get; set; }
        public long TypeId { get; set; }
    }

    public class ShowReportInputViewModel
    {
        public long Id { get; set; }
        public List<ShowReportParametersViewModel> Parameters { get; set; }
    }

    public class ShowReportParametersViewModel
    {
        public long Id { get; set; }
        public string Value { get; set; }
    }
}

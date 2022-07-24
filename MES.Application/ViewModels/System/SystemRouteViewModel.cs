using MES.Application.Library.Enums;
using System.ComponentModel.DataAnnotations;

namespace MES.Application.ViewModels.System
{
    public class SystemRouteViewModel
    {
        public long Id { get; set; }
        public string ControllerName { get; set; }
        public string ActionName { get; set; }
        public string QueryString { get; set; }
        public string DisplayName { get; set; }
        public SystemRouteTypes Type { get; set; } = SystemRouteTypes.Other;
        public long? FunctionId { get; set; }
        public long? SystemTranslateId { get; set; }
        public string RowId { get; set; }
    }

    public class SystemRouteWithFunctionViewModel
    {
        public long Id { get; set; }
        public string ControllerName { get; set; }
        public string ActionName { get; set; }
        public string QueryString { get; set; }
        public string DisplayName { get; set; }
        public SystemRouteTypes Type { get; set; } = SystemRouteTypes.Other;
        public long? FunctionId { get; set; }
        public string FunctionName { get; set; }
        public string RowId { get; set; }
    }

    public class SystemRouteFunctionRoutePairViewModel
    {
        public long? FunctionId { get; set; }
        public long RouteId { get; set; }
    }

    public class FunctionRouteByTypeViewModel
    {
        public string Url { get; set; }
        public string RowId { get; set; }
    }

    public class SystemRouteManagementViewModel
    {
        public long Id { get; set; }

        [Display(Name = "SystemRouteManagementViewModel**ControllerName")]
        public string ControllerName { get; set; }

        [Display(Name = "SystemRouteManagementViewModel**ActionName")]
        public string ActionName { get; set; }

        [Display(Name = "SystemRouteManagementViewModel**QueryString")]
        public string QueryString { get; set; }

        [Display(Name = "SystemRouteManagementViewModel**DisplayName")]
        public string DisplayName { get; set; }

        [Display(Name = "SystemRouteManagementViewModel**Type")]
        [EnumDataType(typeof(SystemRouteTypes))]
        public SystemRouteTypes Type { get; set; }

        [Display(Name = "SystemRouteManagementViewModel**RelatedFunctionTitle")]
        public string RelatedFunctionTitle { get; set; }

        [Display(Name = "SystemRouteManagementViewModel**RowId")]
        public string RowId { get; set; }
    }
}

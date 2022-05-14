using MES.Application.Library.Attributes;
using MES.Application.Library.Enums;
using System.ComponentModel.DataAnnotations;

namespace MES.Application.SearchModels
{
    [SearchModelPath("/Security/SecurityRoute", "")]
    public class SystemRouteSearchModel
    {
        public string ControllerName { get; set; }
        public string ActionName { get; set; }
        public string QueryString { get; set; }

        [SelectedByDefaultForSearch]
        public string DisplayName { get; set; }

        [EnumDataType(typeof(SystemRouteTypes))]
        public SystemRouteTypes Type { get; set; }
    }
}

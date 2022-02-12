using MES.Application.Library.Enums;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MES.Application.SearchModels
{
    public class SystemRouteSearchModel
    {
        public long Id { get; set; }
        public string ControllerName { get; set; }
        public string ActionName { get; set; }
        public string QueryString { get; set; }
        public string DisplayName { get; set; }

        [EnumDataType(typeof(SystemRouteTypes))]
        public SystemRouteTypes Type { get; set; }

        [ForeignKey(nameof(SystemFunction))]
        public long? FunctionId { get; set; }
        public SystemFunctionSearchModel SystemFunction { get; set; }

        public ICollection<SystemNavigationMapSearchModel> SystemNavigationMaps_RouteId { get; set; }
    }
}

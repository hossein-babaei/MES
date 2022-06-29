using MES.Application.Library.Attributes;
using MES.Application.Library.Enums;
using MES.Domain.Models;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MES.Application.SearchModels
{
    [RelatedModel(nameof(SystemNavigationMap))]
    public class SystemNavigationMapSearchModel
    {
        public long Id { get; set; }
        public string Title { get; set; }

        [EnumDataType(typeof(NavigationMapTypes))]
        public NavigationMapTypes Type { get; set; }
        public string Url { get; set; }
        public int Sequence { get; set; }
        public string Icon { get; set; }
        public long ParentId { get; set; }
        public bool IsChild { get; set; }
        public HierarchyId TreeId { get; set; } //re-factor

        [ForeignKey(nameof(NavigationMapType))]
        public long TypeId { get; set; }
        public SystemNavigationMapTypeSearchModel NavigationMapType { get; set; }

        [ForeignKey(nameof(SystemFunction))]
        public long? FunctionId { get; set; }
        public SystemFunctionSearchModel SystemFunction { get; set; }

        [ForeignKey(nameof(SystemSecurityRoute))]
        public long? RouteId { get; set; }
        public SystemRouteSearchModel SystemSecurityRoute { get; set; }
    }

    [RelatedModel(nameof(SystemNavigationMap))]
    [SearchModelPath("/NavigationMap/NavigationMap_Search", "")]
    public class NavigationMapWithTranslateSearchModel
    {
        [SelectedByDefaultForSearch]
        [LookupDisplayValue]
        [LookupStatus]
        public string Title { get; set; }

        [EnumDataType(typeof(NavigationMapTypes))]
        public NavigationMapTypes Type { get; set; }
        public string Url { get; set; }
        public int Sequence { get; set; }
        public string Icon { get; set; }
    }
}

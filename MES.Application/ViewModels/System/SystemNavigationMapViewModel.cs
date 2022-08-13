using MES.Application.Library.Enums;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace MES.Application.ViewModels.System
{
    public class SystemNavigationMapViewModel
    {
        public long Id { get; set; }
        public string Title { get; set; }
        public NavigationMapTypes Type { get; set; } = NavigationMapTypes.Function;
        public string Url { get; set; }
        public int Sequence { get; set; } = 1;
        public string Icon { get; set; }
        public long ParentId { get; set; } = 0;
        public bool IsChild { get; set; }
        public HierarchyId TreeId { get; set; } //re-factor
        public long TypeId { get; set; }
        public long? FunctionId { get; set; }
        public long? RouteId { get; set; }
        public string RowId { get; set; }
    }

    public class NavigationMapSearchViewModel
    {
        public long Id { get; set; }
        public string RowId { get; set; }
        public string Title { get; set; }
        public NavigationMapTypes Type { get; set; }
        public string Url { get; set; }
        public int Sequence { get; set; }
        public string Icon { get; set; }
        public long ParentId { get; set; }

        public NavigationMapSearchParentViewModel Parent { get; set; }
    }

    public class NavigationMapSearchParentViewModel
    {
        public long Id { get; set; }
        public string Title { get; set; }
        public string Icon { get; set; }
    }

    public class NavigationMapPartialViewModel
    {
        public string Title { get; set; }
        public string RowId { get; set; }
        public string Url { get; set; }
    }

    public class NavigationMapWithTranslateViewModel
    {
        public long Id { get; set; }
        public string RowId { get; set; }

        [Display(Name = "NavigationMapWithTranslateViewModel**Title")]
        public string Title { get; set; }

        [Display(Name = "NavigationMapWithTranslateViewModel**TranslatedTitle")]
        public string TranslatedTitle { get; set; }

        [Display(Name = "NavigationMapWithTranslateViewModel**Type")]
        public NavigationMapTypes Type { get; set; }

        [Display(Name = "NavigationMapWithTranslateViewModel**Url")]
        public string Url { get; set; }

        [Display(Name = "NavigationMapWithTranslateViewModel**Sequence")]
        public int Sequence { get; set; } = 1;

        [Display(Name = "NavigationMapWithTranslateViewModel**Icon")]
        public string Icon { get; set; }
        public long ParentId { get; set; }
        public string TreeId { get; set; }

        public bool IsVisible { get; set; }
        public bool IsExpanded { get; set; }
        public int LevelNo { get; set; }
        public bool HasChild { get; set; }
        public int ChildCount { get; set; }
    }

    public class CreateNavigationMapViewModel
    {
        [Display(Name = "CreateNavigationMapViewModel**Title")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        [StringLength(64, MinimumLength = 2, ErrorMessage = "{0} must be between {2} and {1} characters.")]
        public string Title { get; set; }

        [Display(Name = "CreateNavigationMapViewModel**TranslatedTitle")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        [StringLength(64, MinimumLength = 2, ErrorMessage = "{0} must be between {2} and {1} characters.")]
        public string TranslatedTitle { get; set; }

        [Display(Name = "CreateNavigationMapViewModel**Type")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        public NavigationMapTypes Type { get; set; } = NavigationMapTypes.Function;

        [Display(Name = "CreateNavigationMapViewModel**Url")]
        public string Url { get; set; }

        [Display(Name = "CreateNavigationMapViewModel**Sequence")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        public int Sequence { get; set; } = 1;

        public long ParentId { get; set; }

        public long TypeId { get; set; }

        [Display(Name = "CreateNavigationMapViewModel**SystemFunction")]
        public long? FunctionId { get; set; }

        [Display(Name = "CreateNavigationMapViewModel**Icon")]
        public string Icon { get; set; }

        [Display(Name = "CreateNavigationMapViewModel**FunctionRouteType")]
        public SystemRouteTypes FunctionRouteType { get; set; }

        [Display(Name = "CreateNavigationMapViewModel**FunctionRouteQueryString")]
        public string FunctionRouteQueryString { get; set; }

        public string FunctionRouteRowId { get; set; }
    }

    public class EditNavigationMapViewModel
    {
        public long Id { get; set; }

        [Display(Name = "EditNavigationMapViewModel**Title")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        [StringLength(64, MinimumLength = 2, ErrorMessage = "{0} must be between {2} and {1} characters.")]
        public string Title { get; set; }

        [Display(Name = "EditNavigationMapViewModel**TranslatedTitle")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        [StringLength(64, MinimumLength = 2, ErrorMessage = "{0} must be between {2} and {1} characters.")]
        public string TranslatedTitle { get; set; }

        [Display(Name = "EditNavigationMapViewModel**Type")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        public NavigationMapTypes Type { get; set; } = NavigationMapTypes.Function;

        [Display(Name = "EditNavigationMapViewModel**Url")]
        public string Url { get; set; }

        [Display(Name = "EditNavigationMapViewModel**Sequence")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        public int Sequence { get; set; } = 1;

        public long ParentId { get; set; }

        [Display(Name = "EditNavigationMapViewModel**SystemFunction")]
        public long? FunctionId { get; set; }

        [Display(Name = "EditNavigationMapViewModel**Icon")]
        public string Icon { get; set; }

        [Display(Name = "EditNavigationMapViewModel**FunctionRouteType")]
        public SystemRouteTypes FunctionRouteType { get; set; } = SystemRouteTypes.Other;

        [Display(Name = "EditNavigationMapViewModel**FunctionRouteQueryString")]
        public string FunctionRouteQueryString { get; set; }

        public string FunctionRouteRowId { get; set; }
    }

    public class SidebarNavigationMapViewModel
    {
        public long Id { get; set; }
        public string RowId { get; set; }
        public string Title { get; set; }
        public NavigationMapTypes Type { get; set; }
        public string Url { get; set; }
        public int Sequence { get; set; } = 1;
        public string Icon { get; set; }
        public long ParentId { get; set; }
        public bool IsChild { get; set; }
        public long? RouteId { get; set; }
    }

    public class SystemNavigationMapJsonViewModel
    {
        public long Id { get; set; }
        public string Title { get; set; }
        public NavigationMapTypes Type { get; set; } = NavigationMapTypes.Function;
        public int Sequence { get; set; } = 1;
        public long ParentId { get; set; } = 0;
        public bool IsChild { get; set; }
        public string TreeId { get; set; }
        public long TypeId { get; set; }
        public string RowId { get; set; }
    }
}

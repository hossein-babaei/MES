using MES.Domain;
using MES.Domain.Enums;
using System.ComponentModel.DataAnnotations;

namespace MES.Mvc.Models
{
    public class NavigationMapSearchVM
    {
        public long Id { get; set; }
        public string RowId { get; set; }
        public string Title { get; set; }
        public NavigationMapTypes Type { get; set; }
        public string Url { get; set; }
        public int Sequence { get; set; }
        public string Icon { get; set; }
        public long ParentId { get; set; }

        public NavigationMapSearchParentVM Parent { get; set; }
    }

    public class NavigationMapSearchParentVM
    {
        public long Id { get; set; }
        public string Title { get; set; }
        public string Icon { get; set; }
    }

    public class NavigationMapPartialVM
    {
        public string Title { get; set; }
        public string RowId { get; set; }
        public string Url { get; set; }
    }

    public class NavigationMapVM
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

    public class NavigationMapWithTranslateVM
    {
        public long Id { get; set; }

        [Display(Name = "NavigationMap**Title")]
        public string Title { get; set; }

        [Display(Name = "NavigationMap**TranslatedTitle")]
        public string TranslatedTitle { get; set; }

        [Display(Name = "NavigationMap**Type")]
        public NavigationMapTypes Type { get; set; }

        [Display(Name = "NavigationMap**Url")]
        public string Url { get; set; }

        [Display(Name = "NavigationMap**Sequence")]
        public int Sequence { get; set; } = 1;

        [Display(Name = "NavigationMap**Icon")]
        public string Icon { get; set; }

        public long ParentId { get; set; }
    }

    public class CreateNavigationMapVM
    {
        [Display(Name = "NavigationMap**Title")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        [StringLength(64, MinimumLength = 2, ErrorMessage = "{0} must be between {2} and {1} characters.")]
        public string Title { get; set; }

        [Display(Name = "NavigationMap**TranslatedTitle")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        [StringLength(64, MinimumLength = 2, ErrorMessage = "{0} must be between {2} and {1} characters.")]
        public string TranslatedTitle { get; set; }

        [Display(Name = "NavigationMap**Type")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        public NavigationMapTypes Type { get; set; } = NavigationMapTypes.Function;

        [Display(Name = "NavigationMap**Url")]
        public string Url { get; set; }

        [Display(Name = "NavigationMap**Sequence")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        public int Sequence { get; set; } = 1;

        public long ParentId { get; set; }

        public long TypeId { get; set; }

        [Display(Name = "NavigationMap**SystemFunction")]
        public long? FunctionId { get; set; }

        [Display(Name = "NavigationMap**Icon")]
        public string Icon { get; set; }

        [Display(Name = "NavigationMap**FunctionRouteType")]
        public byte FunctionRouteType { get; set; }

        [Display(Name = "NavigationMap**FunctionRouteQueryString")]
        public string FunctionRouteQueryString { get; set; }

        public string FunctionRouteRowId { get; set; }
    }

    public class EditNavigationMapVM
    {
        public long Id { get; set; }

        [Display(Name = "NavigationMap**Title")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        [StringLength(64, MinimumLength = 2, ErrorMessage = "{0} must be between {2} and {1} characters.")]
        public string Title { get; set; }

        [Display(Name = "NavigationMap**TranslatedTitle")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        [StringLength(64, MinimumLength = 2, ErrorMessage = "{0} must be between {2} and {1} characters.")]
        public string TranslatedTitle { get; set; }

        [Display(Name = "NavigationMap**Type")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        public NavigationMapTypes Type { get; set; } = NavigationMapTypes.Function;

        [Display(Name = "NavigationMap**Url")]
        public string Url { get; set; }

        [Display(Name = "NavigationMap**Sequence")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        public int Sequence { get; set; } = 1;

        public long ParentId { get; set; }

        [Display(Name = "NavigationMap**SystemFunction")]
        public long? FunctionId { get; set; }

        [Display(Name = "NavigationMap**Icon")]
        public string Icon { get; set; }

        [Display(Name = "NavigationMap**FunctionRouteType")]
        public SystemRouteTypes FunctionRouteType { get; set; }

        [Display(Name = "NavigationMap**FunctionRouteQueryString")]
        public string FunctionRouteQueryString { get; set; }

        public string FunctionRouteRowId { get; set; }
    }

    public class ChangeNavigationMapDropDownVM
    {
        public string RowId { get; set; }
        public string Title { get; set; }
        public bool IsSystemic { get; set; }
    }
}

using System.ComponentModel.DataAnnotations;

namespace MES.Application.ViewModels.System
{
    public class SystemNavigationMapTypeViewModel
    {
        public long Id { get; set; }

        [Display(Name = "SystemNavigationMapTypeViewModel**Title")]
        public string Title { get; set; }

        [Display(Name = "SystemNavigationMapTypeViewModel**IsSystemic")]
        public bool IsSystemic { get; set; } = false;
        public string RowId { get; set; }
    }

    public class ChangeNavigationMapDropDownViewModel
    {
        public string RowId { get; set; }
        public string Title { get; set; }
        public bool IsSystemic { get; set; }
        public bool Selected { get; set; } = false;
    }
}

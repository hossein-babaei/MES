using System.ComponentModel.DataAnnotations;

namespace MES.Application.ViewModels.System
{
    public class SystemNavigationMapIconGalleryViewModel
    {
        public long Id { get; set; }

        [Display(Name = "SystemNavigationMapIconGalleryViewModel**IconName")]
        public string IconName { get; set; }
        public string RowId { get; set; }
    }
}

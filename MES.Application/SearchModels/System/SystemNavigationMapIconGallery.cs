using MES.Application.Library.Attributes;

namespace MES.Application.SearchModels
{
    [SearchModelPath("/NavigationMap/SystemNavigationMapIconGallery_Search", "")]
    public class SystemNavigationMapIconGallerySearchModel
    {
        public long Id { get; set; }
        public string IconName { get; set; }
    }
}

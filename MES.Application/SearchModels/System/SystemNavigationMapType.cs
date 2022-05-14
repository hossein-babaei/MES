using MES.Application.Library.Attributes;

namespace MES.Application.SearchModels
{
    [SearchModelPath("/NavigationMap/SystemNavigationMapType_Search", "")]
    public class SystemNavigationMapTypeSearchModel
    {
        [SelectedByDefaultForSearch]
        public long Id { get; set; }
        public string Title { get; set; }
        public bool IsSystemic { get; set; } = false;
    }
}

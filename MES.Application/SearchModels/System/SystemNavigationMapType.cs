using System.Collections.Generic;

namespace MES.Application.SearchModels
{
    public class SystemNavigationMapTypeSearchModel
    {
        public long Id { get; set; }
        public string Title { get; set; }

        public ICollection<SystemNavigationMapSearchModel> Navigations_TypeId { get; set; }
        public bool IsSystemic { get; set; } = false;
    }
}

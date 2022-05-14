using MES.Application.Library.Attributes;

namespace MES.Application.SearchModels
{
    public class SystemModelSearchModel
    {
        [SelectedByDefaultForSearch]
        public string Name { get; set; }
        public string Path { get; set; }
        public bool IsSystemic { get; set; }
    }
}

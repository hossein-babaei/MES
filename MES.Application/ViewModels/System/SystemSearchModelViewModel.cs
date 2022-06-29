namespace MES.Application.ViewModels.System
{
    public class SystemSearchModelViewModel
    {
        public long Id { get; set; }
        public string Name { get; set; }
        public string Path { get; set; }
        public string Namespace { get; set; }
        public string SearchPath { get; set; }
        public string AutoCompletePath { get; set; }
        public string DefaultSelectedProperty { get; set; }
        public string RelatedDomainModelName { get; set; }
        public string RowId { get; set; }
    }
}

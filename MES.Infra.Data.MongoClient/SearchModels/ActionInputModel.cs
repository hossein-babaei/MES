namespace MES.Infra.Data.MongoClient.SearchModels
{
    public class ActionInputModel
    {
        public string Input { get; set; }
        public int? PageNumber { get; set; }
        public int? PageSize { get; set; }
        public string SortBy { get; set; }
        public string SortType { get; set; }
        public string CacheId { get; set; }
        public string TargetControllerForEditUrl { get; set; }
    }
}

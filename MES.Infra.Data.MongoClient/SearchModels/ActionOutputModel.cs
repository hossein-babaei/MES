namespace MES.Infra.Data.MongoClient.SearchModels
{
    public class ActionOutputModel
    {
        public string Input { get; set; }
        public string SortBy { get; set; }
        public string SortType { get; set; }
        public string TargetControllerForEditUrl { get; set; }
    }
}

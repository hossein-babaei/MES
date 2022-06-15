namespace X.PagedList
{
    public enum GlobalSearchType
    {
        Initial,
        NotInitial,
        InitialLookup,
        NotInitialLookup
    }

    public class PagedListRequestModel
    {
        public string[] Input { get; set; }
        public int? PageNumber { get; set; }
        public int? PageSize { get; set; }
        public string SortBy { get; set; }
        public string SortType { get; set; }
        public string CacheId { get; set; }
        public GlobalSearchType SearchType { get; set; }
        public string TargetControllerForEditUrl { get; set; }
    }

    public class SearchDataResponseModel
    {
        public string Input { get; set; }
        public string SortBy { get; set; }
        public string SortType { get; set; }
        public string TargetControllerForEditUrl { get; set; }
    }

}

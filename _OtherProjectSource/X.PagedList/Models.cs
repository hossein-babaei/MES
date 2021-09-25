using System;
using System.Collections.Generic;
using System.Text;

namespace X.PagedList
{
    public class PagedListRequestModel
    {
        public string[] Input { get; set; }
        public int? PageNumber { get; set; }
        public int? PageSize { get; set; }
        public string SortBy { get; set; }
        public string SortType { get; set; }
        public string CacheId { get; set; }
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

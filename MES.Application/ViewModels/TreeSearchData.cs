using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MES.Application.ViewModels
{
    public class TreeSearchData
    {
        public string[] Input { get; set; }
        public string SortBy { get; set; }
        public string SortType { get; set; }
        public string CacheId { get; set; }
        public string TargetControllerForEditUrl { get; set; }
    }
}

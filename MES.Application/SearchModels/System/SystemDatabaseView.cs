using MES.Application.Library.Enums;
using System.ComponentModel.DataAnnotations;

namespace MES.Application.SearchModels.System
{
    public class SystemDatabaseViewSearchModel
    {
        public long Id { get; set; }
        public string ViewName { get; set; }
        public string ViewCommand { get; set; }

        [EnumDataType(typeof(SystemDatabaseViewType))]
        public SystemDatabaseViewType ViewType { get; set; }
    }
}

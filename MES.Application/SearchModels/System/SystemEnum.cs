using System.Collections.Generic;

namespace MES.Application.SearchModels
{
    public class SystemEnumSearchModel
    {
        public long Id { get; set; }
        public string Name { get; set; }

        public ICollection<SystemEnumValueSearchModel> SystemEnumValues_EnumId { get; set; }
    }
}

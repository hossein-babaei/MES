using System.Collections.Generic;

namespace MES.Application.Library.Models
{
    public class EnumWithValueCollectionModel
    {
        public long Id { get; set; }
        public string Name { get; set; }
        public string RowId { get; set; }
        public List<SystemEnumValueModel> EnumValues { get; set; }
    }
}

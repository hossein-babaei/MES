using System.ComponentModel.DataAnnotations.Schema;

namespace MES.Application.SearchModels
{
    public class SystemEnumValueSearchModel
    {
        public long Id { get; set; }
        public string EnumValName { get; set; }
        public int EnumValValue { get; set; }

        [ForeignKey(nameof(SystemEnum))]
        public long EnumId { get; set; }
        public SystemEnumSearchModel SystemEnum { get; set; }
    }
}

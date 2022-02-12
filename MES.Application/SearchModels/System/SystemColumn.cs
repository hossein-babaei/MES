using System.ComponentModel.DataAnnotations.Schema;

namespace MES.Application.SearchModels
{
    public class SystemColumnSearchModel
    {
        public long Id { get; set; }
        public string Name { get; set; }
        public byte Type { get; set; }
        public bool IsDbRequired { get; set; }
        public int Length { get; set; }

        [ForeignKey(nameof(SystemFunction))]
        public long SystemFunctionId { get; set; }
        public SystemFunctionSearchModel SystemFunction { get; set; }
    }
}

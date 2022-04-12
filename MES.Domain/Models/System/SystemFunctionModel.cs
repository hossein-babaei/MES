using System.ComponentModel.DataAnnotations;

namespace MES.Domain.Models.System
{
    public class SystemFunctionModel
    {
        [Key]
        public long Id { get; set; }

        public long SystemModelId { get; set; }
        public SystemModel SystemModel { get; set; }

        public long SystemFunctionId { get; set; }
        public SystemFunction SystemFunction { get; set; }
    }
}

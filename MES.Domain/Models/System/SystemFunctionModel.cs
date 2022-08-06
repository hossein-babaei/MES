using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MES.Domain.Models.System
{
    public class SystemFunctionModel
    {
        [Key]
        public long Id { get; set; }

        [Display(Name = "SystemFunctionModel**Sequence")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        public int Sequence { get; set; }

        [Display(Name = "SystemFunctionModel**LevelNumber")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        public int LevelNumber { get; set; }

        [ForeignKey(nameof(SystemModel))]
        public long SystemModelId { get; set; }
        public SystemModel SystemModel { get; set; }

        [ForeignKey(nameof(SystemFunction))]
        public long SystemFunctionId { get; set; }
        public SystemFunction SystemFunction { get; set; }
    }
}

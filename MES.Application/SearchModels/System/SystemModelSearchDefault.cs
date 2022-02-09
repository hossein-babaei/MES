using MES.Application.Library.Attributes;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MES.Application.SearchModels
{
    public class SystemModelSearchDefault
    {
        [Key]
        public long Id { get; set; }

        [Display(Name = "SystemModelSearchDefault**PropertyName")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        [StringLength(128)]
        public string PropertyName { get; set; }

        [Required]
        [ForeignKey(nameof(SystemModel))]
        public long SystemModelId { get; set; }
        public SystemModel SystemModel { get; set; }

        [StringLength(450)]
        [Required]
        [ForeignKey(nameof(ApplicationUser))]
        public string UserId { get; set; }
        public ApplicationUser ApplicationUser { get; set; }


        [Required]
        [IgnoreProperty]
        [StringLength(36)]
        public string RowId { get; set; } = Guid.NewGuid().ToString();

        [Required]
        [IgnoreProperty]
        [Timestamp]
        public byte[] RowVersion { get; set; } = new byte[] { (byte)DateTime.Now.Ticks };
    }
}

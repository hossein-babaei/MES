using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MES.Domain.Models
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
        public long SystemModelId { get; set; }
        public SystemModel SystemModel { get; set; }

        [ForeignKey(nameof(ApplicationUser))]
        [StringLength(450)]
        [Required]
        public string UserId { get; set; }
        public ApplicationUser ApplicationUser { get; set; }


        [StringLength(36)]
        public string RowId { get; set; } = Guid.NewGuid().ToString();

        [Timestamp]
        public byte[] RowVersion { get; set; }
    }
}

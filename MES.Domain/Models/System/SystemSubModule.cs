using MES.Application.Library.Attributes;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MES.Domain.Models
{
    [Index(nameof(RowId), IsUnique = true)]
    public class SystemSubModule
    {
        [Key]
        public long Id { get; set; }

        [Display(Name = "SystemSubModule**Name")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        [StringLength(64, MinimumLength = 2, ErrorMessage = "{0} must be between {2} and {1} characters.")]
        public string Name { get; set; }

        [Display(Name = "SystemSubModule**ShortName")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        [StringLength(8, MinimumLength = 2, ErrorMessage = "{0} must be between {2} and {1} characters.")]
        public string ShortName { get; set; }

        [Display(Name = "SystemSubModule**Code")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        [StringLength(8, MinimumLength = 4, ErrorMessage = "{0} must be between {2} and {1} characters.")]
        public string Code { get; set; }

        [Display(Name = "SystemSubModule**Note")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        public string Note { get; set; }

        [Display(Name = "SystemSubModule**ValidFrom")]
        public DateTime ValidFrom { get; set; } = DateTime.Now;

        [Display(Name = "SystemSubModule**ValidTo")]
        public DateTime? ValidTo { get; set; }

        [ForeignKey(nameof(SystemModule))]
        public long ModuleId { get; set; }
        public SystemModule SystemModule { get; set; }

        public ICollection<SystemFunction> SystemFunctions_SubModuleId { get; set; }
        public ICollection<SupportTicketingRoom> SupportTicketingRooms_SubModuleId { get; set; }
        public ICollection<SupportTicketingSupporterAccess> SupportTicketingSupporterAccesses_SubModuleId { get; set; }

        public ICollection<SystemSecurityUserPermission> SystemSecurityUserPermissions_SubModuleId { get; set; }
        public ICollection<SystemSecurityRolePermission> SystemSecurityRolePermissions_SubModuleId { get; set; }

        [Required]
        [StringLength(36)]
        [IgnoreProperty]
        public string RowId { get; set; } = Guid.NewGuid().ToString();

        [Required]
        [Timestamp]
        [IgnoreProperty]
        public byte[] RowVersion { get; set; } = new byte[] { (byte)DateTime.Now.Ticks };
    }
}

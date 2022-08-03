using MES.Application.Library.Attributes;
using MES.Domain.Models.System;
using MES.Domain.Models.Workflow;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MES.Domain.Models
{
    [Index(nameof(RowId), IsUnique = true)]
    public class SystemFunction
    {
        [Key]
        public long Id { get; set; }

        [Display(Name = "SystemFunction**Name")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        [StringLength(64, MinimumLength = 2, ErrorMessage = "{0} must be between {2} and {1} characters.")]
        public string Name { get; set; }

        [Display(Name = "SystemFunction**TableName")]
        [StringLength(64, MinimumLength = 2, ErrorMessage = "{0} must be between {2} and {1} characters.")]
        public string TableName { get; set; }

        [Display(Name = "SystemFunction**TableId")]
        public long? TableId { get; set; }

        //[Display(Name = "SystemFunction**Url")]
        //[Required(ErrorMessage = "Filling {0} is required.")]
        //public string Url { get; set; }

        [Display(Name = "SystemFunction**Code")]
        [StringLength(8, MinimumLength = 4, ErrorMessage = "{0} must be between {2} and {1} characters.")]
        public string Code { get; set; }

        [Display(Name = "SystemFunction**Predecessor")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        public int Predecessor { get; set; } = 0;

        public DateTime CreateDate { get; set; } = DateTime.Now;

        public DateTime? LastModifiedDate { get; set; }

        [Display(Name = "SystemFunction**ValidFrom")]
        public DateTime ValidFrom { get; set; } = DateTime.Now;

        [Display(Name = "SystemFunction**ValidTo")]
        public DateTime? ValidTo { get; set; }

        [StringLength(450)]
        [ForeignKey(nameof(ApplicationUser))]
        public string CreatorId { get; set; }
        public ApplicationUser ApplicationUser { get; set; }

        [Display(Name = "SystemFunction**SubModule")]
        [ForeignKey(nameof(SystemSubModule))]
        public long SubModuleId { get; set; }
        public SystemSubModule SystemSubModule { get; set; }

        public ICollection<SystemNavigationMap> NavigationMaps_FunctionId { get; set; }
        public ICollection<SystemColumn> SystemColumns_SystemFunctionId { get; set; }
        public ICollection<SystemRoute> SystemSecurityRoutes_FunctionId { get; set; }
        public ICollection<SupportTicketingRoom> SupportTicketingRooms_FunctionId { get; set; }
        public ICollection<SupportTicketingSupporterAccess> SupportTicketingSupporterAccesses_FunctionId { get; set; }

        public ICollection<SystemSecurityUserPermission> SystemSecurityUserPermissions_FunctionId { get; set; }
        public ICollection<SystemSecurityRolePermission> SystemSecurityRolePermissions_FunctionId { get; set; }

        public ICollection<WorkflowStep> WorkflowSteps_FunctionId { get; set; }

        public ICollection<SystemFunctionModel> SystemFunctionModels_SystemFunctionId { get; set; }

        public ICollection<SystemReport> SystemReports_SystemFunctionId { get; set; }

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
